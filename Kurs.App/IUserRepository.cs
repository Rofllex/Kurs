using Kurs.Domain;

namespace Kurs.App
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int userId, CancellationToken ct);
        Task<IEnumerable<User>> GetAsync(int offset, int count, CancellationToken ct);
        Task UpdateAsync(User user, CancellationToken ct);
        Task<User> AddAsync(User user, CancellationToken ct);
    }
}
