using System.Net;

namespace Kurs.WebApi
{
    internal interface IEndpointHandler
    {
        Task HandleAsync(HttpListenerContext ctx, CancellationToken ct);
    }
}
