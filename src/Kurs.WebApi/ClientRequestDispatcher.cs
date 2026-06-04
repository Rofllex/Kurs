using System.Net;

namespace Kurs.WebApi
{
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

            if (localPath != "/")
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
}
