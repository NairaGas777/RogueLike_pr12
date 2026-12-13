using System.Collections.Generic;

namespace RogueLike.Services
{
    /// <summary>
    /// Единственный источник случайности в игре. Все шансы и случайные
    /// величины (сундук/враг, тип врага, крит, заморозка, блок 70–100%)
    /// получаются через него.
    /// </summary>
    public interface IRandomSource
    {
        /// <summary>Целое число от minInclusive до maxExclusive (не включая).</summary>
        int Next(int minInclusive, int maxExclusive);

        /// <summary>Вещественное число в диапазоне [min; max].</summary>
        double NextRange(double min, double max);

        /// <summary>true с вероятностью probability (0..1).</summary>
        bool Chance(double probability);

        /// <summary>Случайный элемент списка.</summary>
        T Pick<T>(IReadOnlyList<T> items);
    }
}
