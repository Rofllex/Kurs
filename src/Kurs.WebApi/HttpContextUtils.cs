using System.Net;
using System.Text.Json;

namespace Kurs.WebApi
{
    internal static class HttpContextUtils
    {
        public static async Task RespondJsonAsync<TJsonResult>(this HttpListenerResponse response, TJsonResult result, HttpStatusCode statusCode, CancellationToken ct = default)
        {
            response.StatusCode = (int)statusCode;
            response.Headers[HttpResponseHeader.ContentType] = "application/json; charset=utf-8";
            await JsonSerializer.SerializeAsync(response.OutputStream, result, cancellationToken: ct);
            response.Close();
        }
    }
}
