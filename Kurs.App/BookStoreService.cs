using Kurs.Domain;

namespace Kurs.App
{
    public class BookStoreService
    {
        private readonly BookService _bookService;
        private readonly IWalletRepository _walletService;
        public BookStoreService(IWalletRepository walletService, BookService bookService)
        {
            _walletService = walletService;
            _bookService = bookService;
            //_bookDiscountPolicy = dicountPolicy;
        }

        public async Task<WalletChargeResult> BuyBookAsync(User user, Book book, CancellationToken ct)
        {

            var wallet = await _walletService.GetByUserAsync(user, ct);
            var buyResult = _bookService.BuyBook(wallet, book);
            if (buyResult == BuyBookErrorReason.Success)
                return new WalletChargeResult(true, string.Empty);
            return new WalletChargeResult(false, buyResult switch
            {
                BuyBookErrorReason.NotEnoughMoney => "Недостаточно средств",
                BuyBookErrorReason.UserHasBook => "У пользователя уже есть эта книга",
                _ => "Неизвестная ошибка"
            });
        }
    }
}
