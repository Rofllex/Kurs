namespace Kurs.Domain
{
    /// <summary>
    /// Класс книги.
    /// </summary>
    public class Book
    {
        public Book(int id, string name, Author author, decimal price)
        {
            if (price <= 0.0m)
                throw new Exception("Цена не может быть меньше или равной 0");
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(author);

            Id = id;
            Name = name;
            Author = author;
            Price = price;
        }

        public int Id { get; }

        /// <summary>
        /// Название книги
        /// </summary>
        public string Name { get; }
        /// <summary>
        /// Автор
        /// </summary>
        public Author Author { get; }
        /// <summary>
        /// Цена
        /// </summary>
        public decimal Price { get; }
    }
}
