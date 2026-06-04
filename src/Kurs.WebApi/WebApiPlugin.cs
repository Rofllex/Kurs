using Kurs.Plugin.Contract;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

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
                    [new EndRouteKey("/", HttpMethod.Get)] = typeof(HomePageHandler),
                    [new EndRouteKey("/users", HttpMethod.Get)] = typeof(GetUsersHandler),
                    [new EndRouteKey("/books", HttpMethod.Get)] = typeof(GetBooksHandler),
                    [new EndRouteKey("/authors", HttpMethod.Get)] = typeof(GetAuthorsHandler),
                    [new EndRouteKey("/changeWallet", HttpMethod.Get)] = typeof(ChangeWalletHandler),
                    [new EndRouteKey("/buyBook", HttpMethod.Get)] = typeof(BuyBookHandler),
                };

                return new RequestHandlerProvider(handlers, services);
            });
            services.AddSingleton<ClientRequestDispatcher>();
        }
    }
}
