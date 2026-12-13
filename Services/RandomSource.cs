using System;
using System.Collections.Generic;

namespace RogueLike.Services
{
    public class RandomSource : IRandomSource
    {
        private readonly Random _random;

        public RandomSource() { _random = new Random(); }

        /// <summary>С фиксированным seed удобно повторять игру при отладке.</summary>
        public RandomSource(int seed) { _random = new Random(seed); }

        public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);

        public double NextRange(double min, double max) => min + _random.NextDouble() * (max - min);

        public bool Chance(double probability) => _random.NextDouble() < probability;

        public T Pick<T>(IReadOnlyList<T> items) => items[_random.Next(items.Count)];
    }
}
