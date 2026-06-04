using Kurs.App;
using Kurs.Domain;

namespace Kurs.InMemoryDb
{
    internal class InMemoryAuthorRepository : IAuthorRepository
    {
        private readonly InMemoryDatabaseContext _dbContext;

        public InMemoryAuthorRepository(InMemoryDatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Author> AddAuthorAsync(Author author, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            int idx = _dbContext.GetNewIndex();
            Author createdAuthor = _dbContext.Authors[idx] = new Author(idx, author.FirstName, author.LastName, author.BirthDate);
            return Task.FromResult(createdAuthor);
        }

        public Task<IEnumerable<Author>> GetAsync(int offset, int count, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult(_dbContext.Authors.Values.Skip(offset).Take(count));
        }

        public Task UpdateAsync(Author author, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (author.Id == 0)
                throw new Exception("Unrecognized author id");
            _dbContext.Authors[author.Id] = new Author(author.Id, author.FirstName, author.LastName, author.BirthDate);
            return Task.CompletedTask;
        }

        public Task<Author> GetByIdAsync(int authorId, CancellationToken ct)
        {
            return Task.FromResult(_dbContext.Authors[authorId]);
        }
    }
}
