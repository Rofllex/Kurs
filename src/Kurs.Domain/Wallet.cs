namespace Kurs.Domain
{
    public class Wallet
    {
        public Wallet(int id, User owner, decimal balance)
        {
            ArgumentNullException.ThrowIfNull(owner);

            Id = id;
            Owner = owner;
            Balance = balance;
        }

        public int Id { get; }
        /// <summary>
        /// Владелец кошелька.
        /// </summary>
        public User Owner { get; }
        /// <summary>
        /// Баланс кошелька.
        /// </summary>
        public decimal Balance { get; private set; }

        public bool TrySubtract(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма списания должна быть положительной");
            if (Balance < amount)
                return false;
            Balance -= amount;
            return true;
        }
    }
}
