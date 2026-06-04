using Kurs.Domain;

namespace Kurs.App
{
    public interface IWalletRepository
    {
        Task ChargeAsync(Wallet wallet, decimal amount, CancellationToken ct);
        Task<Wallet> GetByUserAsync(User user, CancellationToken ct);
        Task<Wallet> CreateAsync(Wallet wallet, CancellationToken ct);
        Task ReplenishAsync(Wallet wallet, decimal amount, CancellationToken ct);
        Task SetBalanceAsync(Wallet wallet, decimal neBalance, CancellationToken ct);
    }
}
