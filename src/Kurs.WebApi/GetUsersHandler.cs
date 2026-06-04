using Kurs.App;
using System.Collections.Specialized;
using System.Net;
using System.Web;

namespace Kurs.WebApi
{
    internal class GetUsersHandler : IEndpointHandler
    {
        private readonly IUserRepository _users;
        private readonly IWalletRepository _wallets;
        private readonly IBookRepository _books;

        public GetUsersHandler(IUserRepository users, IWalletRepository wallets, IBookRepository books)
        {
            _users = users;
            _wallets = wallets;
            _books = books;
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
                var books = await _books.GetUserBooksAsync(u, ct);
                dtos.Add(new UserResponseDTO(u.Id, u.FirstName, u.LastName, u.BirthDate, wallet.Balance, books.Select(b => new UserBookResponseDTO(b.Id, b.Name)).ToArray()));
            }

            await ctx.Response.RespondJsonAsync(dtos, HttpStatusCode.OK, ct);
        }


        private class UserResponseDTO
        {
            public UserResponseDTO(int id, string firstName, string lastName, DateTime birthDate, decimal balance, UserBookResponseDTO[] books)
            {
                Id = id;
                FirstName = firstName;
                LastName = lastName;
                BirthDate = birthDate;
                Balance = balance;
                Books = books;
            }

            public int Id { get; }
            public string FirstName { get; }
            public string LastName { get; }
            public DateTime BirthDate { get; }
            public decimal Balance { get; }
        
            public UserBookResponseDTO[] Books { get; }
        }

        private class UserBookResponseDTO
        {
            public UserBookResponseDTO(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public int Id { get; }
            public string Name { get; }
        }
    }
}
