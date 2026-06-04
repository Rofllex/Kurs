using Kurs.App;
using Kurs.Domain;

namespace Kurs.InMemoryDb
{
    internal class InMemoryWalletRepository : IWalletRepository
    {
        private readonly InMemoryDatabaseContext _dbContext;

        public InMemoryWalletRepository(InMemoryDatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task ChargeAsync(Wallet wallet, decimal amount, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (wallet.Id <= 0)
                throw new Exception("Invalid wallet id");
            _dbContext.Wallets[wallet.Id] = new Wallet(wallet.Id, wallet.Owner, _dbContext.Wallets[wallet.Id].Balance - amount);
            return Task.CompletedTask;
        }

        public Task<Wallet> CreateAsync(Wallet wallet, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            if (wallet.Owner.Id <= 0)
                throw new ArgumentException("Invalid wallet owner id");
            if (!_dbContext.Users.TryGetValue(wallet.Owner.Id, out User? u))
                throw new Exception("User not found");
            int walletId = _dbContext.GetNewIndex();
            Wallet result = _dbContext.Wallets[walletId] = new Wallet(walletId, u, 0.0m);
            return Task.FromResult(result);
        }

        public Task<Wallet> GetByUserAsync(User user, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult<Wallet>(_dbContext.Wallets.First(w => w.Value.Owner.Id == user.Id).Value);
        }

        public Task ReplenishAsync(Wallet wallet, decimal amount, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            _dbContext.Wallets[wallet.Id] = new Wallet(wallet.Id, wallet.Owner, _dbContext.Wallets[wallet.Id].Balance + amount);
            return Task.CompletedTask;
        }

        public Task SetBalanceAsync(Wallet wallet, decimal newBalance, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            _dbContext.Wallets[wallet.Id] = new Wallet(wallet.Id, wallet.Owner, newBalance);
            return Task.CompletedTask;
        }
    }
}
