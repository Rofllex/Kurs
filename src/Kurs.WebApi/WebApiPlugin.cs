using Kurs.App;
using Kurs.Plugin.Contract;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Immutable;
using System.Collections.Specialized;
using System.Net;
using System.Text.Json;
using System.Web;

namespace Kurs.WebApi
{
    public class WebApiPlugin : IPlugin
    {
        public string Name => "WebApi_Plugin";

        public void Register(PluginEnvironment environment, IServiceCollection services)
        {
            services.AddOptions<WebApiListenerOptions>()
                    .Configure<IConfiguration>((opt, conf) =>
                    {
                        conf.GetSection(WebApiListenerOptions.SectionName).Bind(opt);
                    })
                    .Validate((options) =>
                    {
                        if (string.IsNullOrWhiteSpace(options.BindingAddress))
                            return true;
                        return IPEndPoint.TryParse(options.BindingAddress, out _);
                    }, $"{WebApiListenerOptions.SectionName}:{nameof(WebApiListenerOptions.BindingAddress)} invalid address");
            services.AddHostedService<WebApiListener>();
            services.AddSingleton<RequestHandlerProvider>(services =>
            {
                var handlers = new Dictionary<EndRouteKey, Type>()
                {
                    [new EndRouteKey("/users", HttpMethod.Get)] = typeof(GetUsersHandler)
                };

                return new RequestHandlerProvider(handlers, services);
            });
            services.AddSingleton<ClientRequestDispatcher>();
        }
    }

    internal class WebApiListenerOptions
    {
        public const string SectionName = "WebApi";


        public string BindingAddress { get; set; } = string.Empty;
    }

    internal class WebApiListener : BackgroundService
    {
        private readonly WebApiListenerOptions _opts;
        private readonly ILogger<WebApiListener> _logger;
        private readonly ClientRequestDispatcher _clientDispatcher;

        public WebApiListener(ILogger<WebApiListener> logger, IOptions<WebApiListenerOptions> opts, ClientRequestDispatcher clientDispatcher)
        {
            _opts = opts.Value;
            _logger = logger;
            _clientDispatcher = clientDispatcher;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (string.IsNullOrWhiteSpace(_opts.BindingAddress))
                return;

            using HttpListener listener = new HttpListener();
            listener.Prefixes.Add($"http://{_opts.BindingAddress}/");
            listener.Start();
            _logger.LogDebug("Listener started! BindingAddress is: '{BindingAddress}'", _opts.BindingAddress);

            stoppingToken.Register(() => { listener.Stop(); });


            while (true)
            {
                HttpListenerContext context;

                try
                {
                    context = await listener.GetContextAsync();
                }
                catch { break; }

                try
                {
                    await HandleClient(context, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при обработке запроса пользователя");
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    context.Response.Close();
                }
            }
        }

        private Task HandleClient(HttpListenerContext context, CancellationToken ct)
        {
            string? localPath = context.Request.Url?.LocalPath;
            _logger.LogDebug("Client accepted: '{RemoteEndPoint}' Path: {RequestPath}", context.Request.RemoteEndPoint, context.Request.Url?.LocalPath ?? string.Empty);
            return _clientDispatcher.HandleAsync(context, ct);
        }
    }

    internal struct EndRouteKey : IComparable<EndRouteKey>
    {
        public EndRouteKey(string methodName, HttpMethod method)
        {
            MethodName = methodName;
            HttpMethod = method;
        }

        public string MethodName { get; }
        public HttpMethod HttpMethod { get; }


        public int CompareTo(EndRouteKey other)
        {
            int compareResult = MethodName.CompareTo(other.MethodName);
            if (compareResult != 0)
                return HttpMethod.Method.CompareTo(other.HttpMethod.Method);
            return 0;
        }

    }

    internal class RequestHandlerProvider
    {
        private readonly ImmutableDictionary<EndRouteKey, Type> _routes;
        private readonly IServiceProvider _services;

        public RequestHandlerProvider(IEnumerable<KeyValuePair<EndRouteKey, Type>> routes, IServiceProvider services)
        {
            _routes = routes.ToImmutableDictionary();
            _services = services;
        }

        public (IServiceScope, IEndpointHandler)? GetHandler(EndRouteKey key)
        {
            if (!_routes.TryGetValue(key, out Type? implType))
                return null;
            var scope = _services.CreateScope();
            IEndpointHandler handler = (IEndpointHandler)ActivatorUtilities.CreateInstance(scope.ServiceProvider, implType);
            return (scope, handler);
        }
    }

    internal class ClientRequestDispatcher
    {
        private readonly RequestHandlerProvider _handlerProvider;

        public ClientRequestDispatcher(RequestHandlerProvider handlerProvider)
        {
            _handlerProvider = handlerProvider;
        }

        public async Task HandleAsync(HttpListenerContext context, CancellationToken ct)
        {
            string? localPath = context.Request.Url?.LocalPath;
            if (string.IsNullOrWhiteSpace(localPath))
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.Close();
                return;
            }

            localPath = localPath.TrimEnd('/');

            var handlerResult = _handlerProvider.GetHandler(new EndRouteKey(localPath, new HttpMethod(context.Request.HttpMethod)));

            if (!handlerResult.HasValue)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                context.Response.Close();
                return;
            }

            try
            {
                await handlerResult.Value.Item2.HandleAsync(context, ct);
            }
            finally
            {
                handlerResult.Value.Item1.Dispose();
            }
        }
    }


    internal interface IEndpointHandler
    {
        Task HandleAsync(HttpListenerContext ctx, CancellationToken ct);
    }

    internal class GetUsersHandler : IEndpointHandler
    {
        private readonly IUserRepository _users;
        private readonly IWalletRepository _wallets;

        public GetUsersHandler(IUserRepository users, IWalletRepository wallets)
        {
            _users = users;
            _wallets = wallets;
        }

        public async Task HandleAsync(HttpListenerContext ctx, CancellationToken ct)
        {
            NameValueCollection query = HttpUtility.ParseQueryString(ctx.Request.Url!.Query);
            if (!int.TryParse(query["offset"], out int offset))
                offset = 0;
            if (!int.TryParse(query["count"], out int count))
                count = 10;

            List<UserResponseDTO> dtos = new List<UserResponseDTO>();
            foreach (var u in await _users.GetAsync(offset, count, ct))
            {
                var wallet = await _wallets.GetByUserAsync(u, ct);
                dtos.Add(new UserResponseDTO(u.Id, u.FirstName, u.LastName, u.BirthDate, wallet.Balance));
            }

            ctx.Response.StatusCode = (int)HttpStatusCode.OK;
            ctx.Response.Headers[HttpResponseHeader.ContentType] = "application/json";
            ctx.Response.Headers[HttpResponseHeader.ContentEncoding] = "utf8";
            JsonSerializer.Serialize(ctx.Response.OutputStream, dtos);
            ctx.Response.Close();
        }


        private class UserResponseDTO
        {
            public UserResponseDTO(int id, string firstName, string lastName, DateTime birthDate, decimal balance)
            {
                Id = id;
                FirstName = firstName;
                LastName = lastName;
                BirthDate = birthDate;
                Balance = balance;
            }

            public int Id { get; }
            public string FirstName { get; }
            public string LastName { get; }
            public DateTime BirthDate { get; }
            public decimal Balance { get; }
        }
    }


}
