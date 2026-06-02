using Kurs.Domain;

namespace Kurs.App
{
    public interface IAuthorRepository
    {
        Task AddAuthorAsync(Author author, CancellationToken ct);
        Task UpdateAsync(Author author, CancellationToken ct);
        Task<IEnumerable<Author>> GetAsync(int offset, int count, CancellationToken ct);
    }
}
