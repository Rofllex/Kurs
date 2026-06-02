using Kurs.App;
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
        }
    }
}
