using Kurs.Domain;

namespace Kurs.App
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAsync(int offset, int count, CancellationToken ct);
        Task UpdateAsync(User user, CancellationToken ct);
        Task<User> AddAsync(User user, CancellationToken ct);
    }
}
