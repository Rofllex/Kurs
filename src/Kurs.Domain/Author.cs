namespace Kurs.Domain
{
    /// <summary>
    /// Класс автора.
    /// </summary>
    public class Author
    {
        public Author(int id, string firstName, string lastName, DateTime birthDate)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
            ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

            Id = id;
            FirstName = firstName;
            LastName = lastName;
            BirthDate = birthDate;
        }

        public int Id { get; }
        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName { get; }
        /// <summary>
        /// Фамилия
        /// </summary>
        public string LastName { get; }
        /// <summary>
        /// Дата рождения.
        /// </summary>
        public DateTime BirthDate { get; }
    }
}
