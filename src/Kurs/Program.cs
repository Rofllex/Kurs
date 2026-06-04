using Kurs.App;
using Kurs.Domain;
using Kurs.Plugin.Contract;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Runtime.Loader;

namespace Kurs
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            using var host = BuildHost(args);

            var users = host.Services.GetRequiredService<IUserRepository>();
            var wallets = host.Services.GetRequiredService<IWalletRepository>();
            var books = host.Services.GetRequiredService<IBookRepository>();
            var authors = host.Services.GetRequiredService<IAuthorRepository>();

            int i = 1;
            foreach (var user in new List<User>()
            {
                new User(1, "Иван", "Иванов", new DateTime(1990, 5, 12)),
                new User(2, "Елена", "Смирнова", new DateTime(1985, 10, 23)),
                new User(3, "Алексей", "Кузнецов", new DateTime(1992, 3, 8)),
                new User(4, "Мария", "Попова", new DateTime(1998, 7, 19)),
                new User(5, "Дмитрий", "Соколов", new DateTime(1980, 12, 1)),
                new User(6, "Ольга", "Лебедева", new DateTime(1995, 2, 14)),
                new User(7, "Сергей", "Козлов", new DateTime(1988, 9, 30)),
                new User(8, "Наталья", "Новикова", new DateTime(1993, 11, 5)),
                new User(9, "Павел", "Морозов", new DateTime(2000, 4, 25)),
                new User(10, "Екатерина", "Волкова", new DateTime(1997, 8, 17))
            })
            {
                var dbUser = await users.AddAsync(user, default);
                var wallet = await wallets.CreateAsync(new Wallet(0, dbUser, 0), default);
                await wallets.ReplenishAsync(wallet, 500.0m * (i++), default);
            }


            {
                List<Author> authorsList = new List<Author>()
                {
                    new Author(1, "Федор", "Достоевский", new DateTime(1821, 11, 11)),
                    new Author(2, "Лев", "Толстой", new DateTime(1828, 9, 9)),
                    new Author(3, "Михаил", "Булгаков", new DateTime(1891, 5, 15)),
                    new Author(4, "Джордж", "Оруэлл", new DateTime(1903, 6, 25)),
                    new Author(5, "Рэй", "Брэдбери", new DateTime(1920, 8, 22))
                };


                for (i = 0; i < authorsList.Count; ++i)
                    authorsList[i] = await authors.AddAuthorAsync(authorsList[i], default);

                List<Book> booksList = new List<Book>()
                {
                    new Book(1, "Преступление и наказание", authorsList[0], 150.00m),
                    new Book(2, "Идиот", authorsList[0], 120.00m),

                    new Book(3, "Война и мир", authorsList[1], 150.00m),
                    new Book(4, "Анна Каренина", authorsList[1], 100.00m),

                    new Book(5, "Мастер и Маргарита", authorsList[2], 150.00m),
                    new Book(6, "Собачье сердце", authorsList[2], 140.00m),

                    new Book(7, "1984", authorsList[3], 180.00m),
                    new Book(8, "Скотный двор", authorsList[3], 130.00m),

                    new Book(9, "451 градус по Фаренгейту", authorsList[4], 100.00m),
                    new Book(10, "Марсианские хроники", authorsList[4], 170.00m)
                };
                for (i = 0; i < booksList.Count; ++i)
                    booksList[i] = await books.AddBookAsync(booksList[i], default);
            }

            await host.RunAsync();
        }


        private static IHost BuildHost(string[] args)
        {
            HostApplicationBuilder builder = new HostApplicationBuilder(args);
            builder.Logging.AddConsole();
            builder.Logging.SetMinimumLevel(LogLevel.Trace);
            builder.Configuration.AddEnvironmentVariables();
            builder.Configuration.AddCommandLine(args);
            {
                string appDirectoryPath = GetApplicationDirectoryPath();
                string pluginsPath = Path.Combine(appDirectoryPath, "Plugins");
                foreach (var plugin in LoadPlugins(appDirectoryPath, pluginsPath, builder.Services, default))
                    Console.Write("Плагин '{0}' успешно загружен. Сборка: {1}", plugin.Name, plugin.GetType().Assembly);
            }

            builder.Services.AddTransient<BookService>();
            builder.Services.AddTransient<BookStoreService>();

            return builder.Build();
        }


        private static string GetApplicationDirectoryPath()
            => Path.GetDirectoryName(typeof(Program).Assembly.Location);


        private static IEnumerable<IPlugin> LoadPlugins(string appDirectoryPath, string pluginsRootPath, IServiceCollection services, Action<PluginEnvironment>? preparePlugin)
        {
            IPluginLoadStrategy loadStrategy = new DefaultPluginLoadStrategy(AssemblyLoadContext.Default, new DirectoryInfo(appDirectoryPath));

            DirectoryInfo rootDirInfo = new DirectoryInfo(pluginsRootPath);
            if (!rootDirInfo.Exists)
                yield break;

            foreach (var pluginDirInfo in rootDirInfo.GetDirectories())
            {
                IPlugin plugin = loadStrategy.Load(pluginDirInfo);
                PluginEnvironment plugEnvironment = new PluginEnvironment(pluginDirInfo.FullName);
                plugin.Register(plugEnvironment, services);
                yield return plugin;
            }
        }
    }





    internal class PluginNotFoundInDirectoryException : Exception
    {
        public PluginNotFoundInDirectoryException(string directoryPath)
            : base($"Не удалось найти плагин в каталоге '{directoryPath}'")
        {
            DirectoryPath = directoryPath;
        }

        public PluginNotFoundInDirectoryException(string directoryPath, string? message, Exception? innerException)
            : base(message, innerException)
        {
            DirectoryPath = directoryPath;
        }

        public string DirectoryPath { get; }
    }


    internal interface IPluginLoadStrategy
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pluginDirectory"></param>
        /// <returns></returns>
        /// <exception cref="PluginNotFoundInDirectoryException" />
        IPlugin Load(DirectoryInfo pluginDirectory);
    }

    internal class DefaultPluginLoadStrategy : IPluginLoadStrategy
    {
        private readonly AssemblyLoadContext _mainContext;
        private readonly List<PluginAssemblyLoadContext> _pluginContexts = new List<PluginAssemblyLoadContext>();
        private readonly DirectoryInfo _mainAssembliesDirectory;

        private Dictionary<string, Assembly> _loadedAssemblies = new Dictionary<string, Assembly>();


        public DefaultPluginLoadStrategy(AssemblyLoadContext mainLoadContext, DirectoryInfo mainAssembliesDirectory)
        {
            _mainContext = mainLoadContext;
            _mainAssembliesDirectory = mainAssembliesDirectory;
        }

        public IPlugin Load(DirectoryInfo pluginDirectory)
        {
            PluginAssemblyLoadContext loadContext = new PluginAssemblyLoadContext(pluginDirectory);

            foreach (var asmFileInfo in pluginDirectory.GetFiles("*.dll"))
            {
                AssemblyName asmName;

                try
                {
                    asmName = AssemblyName.GetAssemblyName(asmFileInfo.FullName);
                }
                // Игнорируем т.к. это может быть битым файлом или машинной сборкой.
                catch { continue; }


                Assembly asm = ResolveAssembly(asmName, asmFileInfo.FullName);
                Type? pluginType = asm.ExportedTypes.FirstOrDefault(type => type.IsAssignableTo(typeof(IPlugin)) && !type.IsAbstract && !type.IsGenericTypeDefinition);
                if (pluginType is not null)
                    return (IPlugin)Activator.CreateInstance(pluginType)!;
            }

            throw new PluginNotFoundInDirectoryException(pluginDirectory.FullName);
        }

        /// <summary>
        /// Метод разрешения зависимостей.
        /// </summary>
        /// <param name="asmName"></param>
        /// <param name="assemblyFullPath"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private Assembly ResolveAssembly(AssemblyName asmName, string assemblyFullPath)
        {
            if (string.IsNullOrWhiteSpace(asmName.Name))
                throw new ArgumentException("Invalid asmName.Name is null or empty", nameof(asmName));
            // Если этой сборки нет в загруженных сборках в основном контексте.
            if (!_loadedAssemblies.TryGetValue(asmName.Name, out Assembly? asm))
            {
                asm = _mainContext.Assemblies.FirstOrDefault(asm => asm.GetName().Name == asmName.Name);
                if (asm is null)
                    asm = LoadAssembly(_mainContext, assemblyFullPath);
                _loadedAssemblies[asmName.Name] = asm;
            }

            return asm;
        }

        private Assembly LoadAssembly(AssemblyLoadContext ctx, string assemblyFullPath)
        {
            string directoryPath = Path.GetDirectoryName(assemblyFullPath);
            string symbolsFileName = Path.GetFileNameWithoutExtension(assemblyFullPath) + ".pdb";
            string symbolsFilePath = Path.Combine(directoryPath, symbolsFileName);

            using Stream assemblyStream = File.OpenRead(assemblyFullPath);

            Stream? symbolsStream = null;
            if (File.Exists(symbolsFilePath))
                symbolsStream = File.OpenRead(symbolsFilePath);
            try
            {
                return ctx.LoadFromStream(assemblyStream, symbolsStream);
            }
            finally
            {
                symbolsStream?.Dispose();
            }
        }

        private class PluginAssemblyLoadContext : AssemblyLoadContext
        {
            private readonly DirectoryInfo _pluginDirectory;

            public PluginAssemblyLoadContext(DirectoryInfo pluginDirectory)
            {
                _pluginDirectory = pluginDirectory;
            }


        }
    }
}
