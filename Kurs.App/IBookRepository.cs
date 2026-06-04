using Kurs.Domain;

namespace Kurs.App
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetBooksAsync(int offset, int count, CancellationToken ct);
        Task<Book> AddBookAsync(Book book, CancellationToken ct);
        Task UpdateBookAsync(Book book, CancellationToken ct);
        Task<IEnumerable<Book>> GetUserBooksAsync(User user, CancellationToken ct);
        Task<Book?> GetByIdAsync(int bookId, CancellationToken ct);

        Task AddBookToUserAsync(User user, Book book, CancellationToken ct);
        Task<bool> HasBookAsync(User user, Book book, CancellationToken ct);


    }

    public class BuyBookResult
    {
        public BuyBookResult(bool success, string message, decimal walletReminder)
        {
            Success = success;
            Message = message;
            WalletReminder = walletReminder;
        }

        public bool Success { get; private set; }
        public string Message { get; private set; }
        public decimal WalletReminder { get; private set; }
        
    }
}
