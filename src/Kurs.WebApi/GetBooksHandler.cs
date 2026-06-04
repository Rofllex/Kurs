using Kurs.App;
using Kurs.Domain;
using System.Collections.Specialized;
using System.Net;
using System.Web;

namespace Kurs.WebApi
{
    internal class GetBooksHandler : IEndpointHandler
    {
        private readonly IBookRepository _books;

        public GetBooksHandler(IBookRepository books)
        {
            _books = books;
        }


        public async Task HandleAsync(HttpListenerContext ctx, CancellationToken ct)
        {
            NameValueCollection query = HttpUtility.ParseQueryString(ctx.Request.Url!.Query);
            if (!int.TryParse(query["offset"], out int offset))
                offset = 0;
            if (!int.TryParse(query["count"], out int count))
                count = 10;

            List<BookResponseDTO> response = new List<BookResponseDTO>();
            foreach (Book book in await _books.GetBooksAsync(offset, count, ct))
                response.Add(new BookResponseDTO(book.Id, book.Name, book.Price, new BookResponseAuthorDTO(book.Author.FirstName, book.Author.LastName)));
            await ctx.Response.RespondJsonAsync(response, HttpStatusCode.OK, ct);
        }


        private class BookResponseDTO
        {
            public BookResponseDTO(int bookId,string name, decimal price, BookResponseAuthorDTO author)
            {
                Id = bookId;
                Name = name;
                Price = price;
                Author = author;
            }

            public int Id { get; }
            public string Name { get; }
            public decimal Price { get; }
            public BookResponseAuthorDTO Author { get; }
        }

        private class BookResponseAuthorDTO
        {
            public BookResponseAuthorDTO(string firstName, string lastName)
            {
                FirstName = firstName;
                LastName = lastName;
            }

            public string FirstName { get; }
            public string LastName { get; }
        }
    }
}
