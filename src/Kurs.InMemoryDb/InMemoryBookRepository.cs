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

        public Task AddBookAsync(Book book, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (book.Author.Id == 0)
                throw new Exception("Invalid authorid");
            int idx = _dbContext.GetNewIndex();
            _dbContext.Books[idx] = new Book(idx, book.Name, _dbContext.Authors[book.Author.Id], book.Price);
            return Task.CompletedTask;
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
    }
}
