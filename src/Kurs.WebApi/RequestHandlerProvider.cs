using Microsoft.Extensions.DependencyInjection;
using System.Collections.Immutable;

namespace Kurs.WebApi
{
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
}
