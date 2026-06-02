namespace Kurs.Domain
{
    public class User
    {
        public User(int id, string firstName, string lastName, DateTime birthDate)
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
        /// Дата рождения пользователя.
        /// </summary>
        public DateTime BirthDate { get; }
        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName { get; }
        /// <summary>
        /// Фамилия.
        /// </summary>
        public string LastName { get; }
    }
}
