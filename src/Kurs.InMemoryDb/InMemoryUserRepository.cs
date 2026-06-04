using Kurs.App;
using Kurs.Domain;

namespace Kurs.InMemoryDb
{
    internal class InMemoryUserRepository : IUserRepository
    {
        private readonly InMemoryDatabaseContext _dbContext;

        public InMemoryUserRepository(InMemoryDatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<User> AddAsync(User user, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            User userClone = new User(_dbContext.GetNewIndex(), user.FirstName, user.LastName, user.BirthDate);
            _dbContext.Users.TryAdd(userClone.Id, userClone);
            return Task.FromResult<User>(userClone);
        }

        public Task<IEnumerable<User>> GetAsync(int offset, int count, CancellationToken ct)
        {
            return Task.FromResult(_dbContext.Users.Values.Skip(offset).Take(count));
        }

        public Task UpdateAsync(User user, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (user.Id == 0)
                throw new Exception("Unrecognized user");
            if (!_dbContext.Users.TryGetValue(user.Id, out var indb))
                throw new Exception("Invalid user");
            _dbContext.Users[user.Id] = new User(user.Id, user.FirstName, user.LastName, user.BirthDate);
            return Task.CompletedTask;
        }

        public Task<User?> GetByIdAsync(int userId, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            _ = _dbContext.Users.TryGetValue(userId, out User? user);
            return Task.FromResult(user);
        }
    }
}
