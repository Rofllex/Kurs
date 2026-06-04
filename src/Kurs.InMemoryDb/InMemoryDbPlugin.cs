using Kurs.App;
using Kurs.Domain;
using Kurs.Plugin.Contract;
using Microsoft.Extensions.DependencyInjection;

namespace Kurs.InMemoryDb
{
    public class InMemoryDbPlugin : IPlugin
    {
        public string Name => "InMemory_Database";

        public void Register(PluginEnvironment environment, IServiceCollection services)
        {
            services.AddSingleton<InMemoryDatabaseContext>();

            services.AddScoped<IWalletRepository, InMemoryWalletRepository>();
            services.AddScoped<IBookRepository, InMemoryBookRepository>();
            services.AddScoped<IUserRepository, InMemoryUserRepository>();
            services.AddScoped<IAuthorRepository, InMemoryAuthorRepository>();
            services.AddScoped<IUserBooksProvider, UserBooksProvider>();
        }
    }

    internal class UserBooksProvider : IUserBooksProvider
    {
        private readonly InMemoryDatabaseContext _dbContext;

        public UserBooksProvider(InMemoryDatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddBook(User user, Book book)
        {
            List<int> books = _dbContext.UserBooks.GetOrAdd(user.Id, (_) => new List<int>());
            if (!books.Contains(book.Id))
                books.Add(book.Id);
        }

        public bool HasBook(User user, Book book)
        {
            List<int> books = _dbContext.UserBooks.GetOrAdd(user.Id, (_) => new List<int>());
            return books.Contains(book.Id);
        }
    }
}
