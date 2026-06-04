using Kurs.App;
using Kurs.Domain;

namespace Kurs.InMemoryDb
{
    internal class InMemoryBookRepository : IBookRepository
    {
        private readonly InMemoryDatabaseContext _dbContext;

        public InMemoryBookRepository(InMemoryDatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Book> AddBookAsync(Book book, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (book.Author.Id == 0)
                throw new Exception("Invalid authorid");
            int idx = _dbContext.GetNewIndex();
            Book createdBook = _dbContext.Books[idx] = new Book(idx, book.Name, _dbContext.Authors[book.Author.Id], book.Price);
            return Task.FromResult(createdBook);
        }

        public Task<IEnumerable<Book>> GetBooksAsync(int offset, int count, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(_dbContext.Books.Values.Skip(offset).Take(count));
        }

        public Task UpdateBookAsync(Book book, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (book.Id == 0)
                throw new Exception("Invalid book id");
            _dbContext.Books[book.Id] = new Book(book.Id, book.Name, _dbContext.Authors[book.Author.Id], book.Price);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Book>> GetUserBooksAsync(User user, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (!_dbContext.UserBooks.TryGetValue(user.Id, out List<int>? userBooks) || userBooks.Count == 0)
                return Task.FromResult(Enumerable.Empty<Book>());
            return Task.FromResult(userBooks.Select(bookIndex => _dbContext.Books[bookIndex]));        
        }

        

        public Task AddBookToUserAsync(User user, Book book, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            List<int> userBooks = _dbContext.UserBooks.GetOrAdd(user.Id, (_) => new List<int>());
            userBooks.Add(book.Id);
            return Task.CompletedTask;
        }

        public Task<bool> HasBookAsync(User user, Book book, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (_dbContext.UserBooks.TryGetValue(user.Id, out List<int>? userBooks))
                return Task.FromResult(userBooks.Contains(book.Id));
            return Task.FromResult(false);
        }

        public Task<Book?> GetByIdAsync(int bookId, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            _ = _dbContext.Books.TryGetValue(bookId, out Book? book);
            return Task.FromResult(book);
        }
    }
}
