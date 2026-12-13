using RogueLike.Services;

namespace RogueLike.Abilities
{
    /// <summary>Шанс заморозки: игрок пропускает следующий ход.</summary>
    public class FreezeAbility : ISpecialAbility
    {
        public FreezeAbility(double chance)
        {
            Chance = chance;
        }

        public double Chance { get; }

        public string Description => $"заморозка {Chance:P0}";

        public void Apply(AttackContext attack, IRandomSource random)
        {
            if (random.Chance(Chance))
            {
                attack.FreezesTarget = true;
            }
        }
    }
}
