using Kurs.Domain;

namespace Kurs.App
{
    public class BookStoreService
    {
        private readonly IWalletRepository _walletService;
        private readonly IBookDiscountPolicy _bookDiscountPolicy;

        public BookStoreService(IWalletRepository walletService, IBookDiscountPolicy dicountPolicy)
        {
            _walletService = walletService;
            _bookDiscountPolicy = dicountPolicy;
        }

        public async Task<WalletChargeResult> BuyBookAsync(User user, Book book, CancellationToken ct)
        {
            var wallet = await _walletService.GetByUserAsync(user, ct);
            decimal newPrice = _bookDiscountPolicy.CalculateDiscount(new DicountContext(user, book));

            if (!wallet.TrySubtract(newPrice))
                return new WalletChargeResult(false, "Недостаточно средств");
            await _walletService.ChargeAsync(wallet, newPrice, ct);
            return new WalletChargeResult(true, string.Empty);
        }
    }
}
