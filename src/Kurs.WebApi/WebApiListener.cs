using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;

namespace Kurs.WebApi
{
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
}
