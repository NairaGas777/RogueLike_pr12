using RogueLike.Services;

namespace RogueLike.Abilities
{
    /// <summary>Шанс критического удара: урон ×2.</summary>
    public class CriticalStrikeAbility : ISpecialAbility
    {
        public const double DamageMultiplier = 2.0;

        public CriticalStrikeAbility(double chance)
        {
            Chance = chance;
        }

        public double Chance { get; }

        public string Description => $"крит {Chance:P0} (урон ×2)";

        public void Apply(AttackContext attack, IRandomSource random)
        {
            if (random.Chance(Chance))
            {
                attack.Multiplier *= DamageMultiplier;
                attack.IsCritical = true;
            }
        }
    }
}
