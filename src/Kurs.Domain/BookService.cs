namespace Kurs.Domain
{
    public interface IUserBooksProvider
    {
        bool HasBook(User user, Book book);
        void AddBook(User user, Book book);
    }

    public class BookService
    {
        private readonly IUserBooksProvider _booksProvider;
        private readonly IBookDiscountPolicy? _discountPolicy;

        public BookService(IUserBooksProvider booksProvider)
        {
            _booksProvider = booksProvider;
            //_discountPolicy = discountPolicy;
        }

        public BuyBookErrorReason BuyBook(Wallet wallet, Book book)
        {
            if (_booksProvider.HasBook(wallet.Owner, book))
                return BuyBookErrorReason.UserHasBook;
            decimal price;
            if (_discountPolicy != null)
                price = _discountPolicy.CalculateDiscount(new DicountContext(wallet.Owner, book));
            else
                price = book.Price;

            if (!wallet.TrySubtract(price))
                return BuyBookErrorReason.NotEnoughMoney;
            _booksProvider.AddBook(wallet.Owner, book);
            return BuyBookErrorReason.Success;
        }
    }

    public enum BuyBookErrorReason
    {
        Success = 0,
        UserHasBook,
        NotEnoughMoney
    }
}
