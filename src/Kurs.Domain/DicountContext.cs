namespace Kurs.Domain
{
    /// <summary>
    /// Контекст скидки.
    /// </summary>
    public class DicountContext
    {
        public DicountContext(User user, Book book)
        {
            User = user;
            Book = book;
        }

        /// <summary>
        /// Пользователь.
        /// </summary>
        public User User { get; }
        /// <summary>
        /// Книга.
        /// </summary>
        public Book Book { get; }
    }
}
