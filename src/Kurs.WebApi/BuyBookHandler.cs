using Kurs.App;
using Kurs.Domain;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Kurs.WebApi
{
    internal class BuyBookHandler : IEndpointHandler
    {
        private readonly BookStoreService _storeService;
        private readonly IUserRepository _users;
        private readonly IBookRepository _books;

        public BuyBookHandler(BookStoreService storeService, IUserRepository users, IBookRepository books)
        {
            _storeService = storeService;
            _users = users;
            _books = books;
        }

        public async Task HandleAsync(HttpListenerContext ctx, CancellationToken ct)
        {
              if (!int.TryParse(ctx.Request.QueryString["userId"], out int userId))
            {
                await RespondError(ctx, "Parameter 'userId' is empty or have invalid format", ct);
                return;
            }


            if (!int.TryParse(ctx.Request.QueryString["bookId"], out int bookId))
            {
                await RespondError(ctx, "Parameter 'bookId' is empty or have invalid format", ct);
                return;
            }

            User? user = await _users.GetByIdAsync(userId, ct);
            if (user is null)
            {
                await RespondError(ctx, $"User with id {userId} not found", ct);
                return;
            }
            
            Book? book = await _books.GetByIdAsync(bookId, ct);

            if (book is null)
            {
                await RespondError(ctx, $"Book with id {bookId} not found", ct);
                return;
            }

            var buyResult = await _storeService.BuyBookAsync(user, book, ct);
            if (buyResult.Success)
            {
                ctx.Response.StatusCode = (int)HttpStatusCode.OK;
                ctx.Response.Close();
                return;
            }
            else
            {
                await RespondError(ctx, buyResult.Message, ct);
            }
        }

        private Task RespondError(HttpListenerContext ctx, string message, CancellationToken ct = default)
        {
            var dto = new UserRequestErrorDTO(message);
            return ctx.Response.RespondJsonAsync(dto, HttpStatusCode.BadRequest, ct);
        }
    }
}
