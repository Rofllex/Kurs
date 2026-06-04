using Kurs.App;
using Kurs.Domain;
using System.Net;

namespace Kurs.WebApi
{
    internal class ChangeWalletHandler : IEndpointHandler
    {
        private readonly IWalletRepository _wallet;
        private readonly IUserRepository _users;

        public ChangeWalletHandler(IUserRepository users, IWalletRepository wallet)
        {
            _wallet = wallet;
            _users = users;
        }

        public async Task HandleAsync(HttpListenerContext ctx, CancellationToken ct)
        {
            if (!int.TryParse(ctx.Request.QueryString["userId"], out int userId))
            {
                await ctx.Response.RespondJsonAsync(new UserRequestErrorDTO("Parameter 'userId' is not set or invalid number"), HttpStatusCode.BadRequest, ct);
                return;
            }

            if (!decimal.TryParse(ctx.Request.QueryString["newBalance"], out decimal newBalance))
            {
                await ctx.Response.RespondJsonAsync(new UserRequestErrorDTO("Parameter 'newBalance' is not set or invalid number"), HttpStatusCode.BadRequest, ct);
                return;
            }

            newBalance = Math.Max(0.0m, newBalance);

            User? user = await _users.GetByIdAsync(userId, ct);
            if (user is null)
            {
                await ctx.Response.RespondJsonAsync(new UserRequestErrorDTO($"User with id: {userId} not found"), HttpStatusCode.BadRequest, ct);
                return;
            }

            Wallet wallet = await _wallet.GetByUserAsync(user, ct);
            await _wallet.SetBalanceAsync(wallet, newBalance, ct);
            await ctx.Response.RespondJsonAsync(new WalletDTO(wallet.Id, newBalance), HttpStatusCode.OK, ct);
        }

        private class WalletDTO
        {
            public WalletDTO(int id, decimal balance)
            {
                Id = id;
                Balance = balance;
            }

            public int Id { get; }
            public decimal Balance { get; }
        }
    }

    internal class UserRequestErrorDTO
    {
        public UserRequestErrorDTO(string message)
        {
            ErrorMessage = message;
        }
        public string ErrorMessage { get; }
    }
}
