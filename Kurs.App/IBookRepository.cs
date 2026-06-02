using Kurs.Domain;

namespace Kurs.App
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetBooksAsync(int offset, int count, CancellationToken ct);
        Task AddBookAsync(Book book, CancellationToken ct);
        Task UpdateBookAsync(Book book, CancellationToken ct);
    }
}
