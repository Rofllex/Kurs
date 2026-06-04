using System.Net;
using System.Text;

namespace Kurs.WebApi
{
    internal class HomePageHandler : IEndpointHandler
    {
        private const string _htmlPage = """
            <!DOCTYPE html>
            <html>
                <head>
                </head>
                <body>
                    <h2>Доступные методы:</h2>
                    <i>Большинство запросов GET т.к. проще тестировать из браузера</i>
                    <ul>
                        <li>Установить баланс кошелька для пользователя <strong>GET</strong> /changeWallet?userId=100&newBalance=1000</li>
                        <li>Получить список пользователей <strong>GET</strong> /users?offset=0&count=10</li>
                        <li>Получить список книг<strong>GET</strong> /books?offset=0&count=10</li>
                        <li>Получить список авторов<strong>GET</strong> /authors?offset=0&count=10</li>
                        <li>Приобрести книгу /buyBook?userId=1&bookId=2</li>
                    </ul>
                </body>
            </html>
            """;

        private static byte[] _encodedHtmlPage = Encoding.UTF8.GetBytes(_htmlPage);

        public async Task HandleAsync(HttpListenerContext ctx, CancellationToken ct)
        {
            ctx.Response.Headers[HttpResponseHeader.ContentType] = "text/html; charset=utf-8";
            await ctx.Response.OutputStream.WriteAsync(_encodedHtmlPage, ct);
            ctx.Response.OutputStream.Close();
        }
    }
}
