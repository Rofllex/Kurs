namespace Kurs.Domain
{
    /// <summary>
    /// Интерфейс подсчета скидок для книг.
    /// </summary>
    public interface IBookDiscountPolicy
    {
        /// <summary>
        /// Подсчитать скидку.
        /// </summary>
        /// <param name="context">Контекст скидки.</param>
        /// <returns>Новая цена.</returns>
        decimal CalculateDiscount(DicountContext context);
    }

    public class FixedPercentDiscountPolicy : IBookDiscountPolicy
    {
        public FixedPercentDiscountPolicy(decimal percent)
        {
            if (percent >= 99m || percent <= 0)
                throw new ArgumentOutOfRangeException(nameof(percent), "Размер скидки должен быть в пределе (0; 99)");

            Percent = percent;
        }

        /// <summary>
        /// Размер скидки в процентах.
        /// </summary>
        public decimal Percent { get; }

        public decimal CalculateDiscount(DicountContext context)
        {
            return context.Book.Price - (context.Book.Price / 100 * Percent);
        }
    }
}
