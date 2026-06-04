using Kurs.Domain;
using System.Collections.Concurrent;

namespace Kurs.InMemoryDb
{
    internal class InMemoryDatabaseContext
    {
        private int _counter = 0;

        public SemaphoreSlim Lock { get; } = new SemaphoreSlim(1, 1);

        public ConcurrentDictionary<int, User> Users { get; } = new ConcurrentDictionary<int, User>();
        public ConcurrentDictionary<int, List<int>> UserBooks { get; } = new ConcurrentDictionary<int, List<int>>();
        public ConcurrentDictionary<int, Wallet> Wallets { get; } = new ConcurrentDictionary<int, Wallet>();
        public ConcurrentDictionary<int, Book> Books { get; } = new ConcurrentDictionary<int, Book>();
        public ConcurrentDictionary<int, Author> Authors { get; } = new ConcurrentDictionary<int, Author>();


        public int GetNewIndex()
            => Interlocked.Increment(ref _counter);
    }
}
