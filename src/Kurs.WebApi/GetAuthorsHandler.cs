using Kurs.App;
using System.Net;

namespace Kurs.WebApi
{
    internal class GetAuthorsHandler : IEndpointHandler
    {
        private readonly IAuthorRepository _authors;

        public GetAuthorsHandler(IAuthorRepository authors)
        {
            _authors = authors;
        }

        public async Task HandleAsync(HttpListenerContext ctx, CancellationToken ct)
        {
            if (!int.TryParse(ctx.Request.QueryString["offset"], out int offset))
                offset = 0;
            if (!int.TryParse(ctx.Request.QueryString["count"], out int count))
                count = 0;
            List<AuthorDTO> authors = new List<AuthorDTO>();
            foreach (var author in await _authors.GetAsync(offset, count, ct))
                authors.Add(new AuthorDTO(author.Id, author.FirstName, author.LastName, author.BirthDate));
            await ctx.Response.RespondJsonAsync(authors, HttpStatusCode.OK, ct);
        }

        private class AuthorDTO
        {
            public AuthorDTO(int id, string firstName, string lastName, DateTime birthDate)
            {
                Id = id;
                FirstName = firstName;
                LastName = lastName;
                BirthDate = birthDate;
            }

            public int Id { get; }
            public string FirstName { get; }
            public string LastName { get; }
            public DateTime BirthDate { get; }
        }
    }
}
