using RogueLike.Services;

namespace RogueLike.Abilities
{
    /// <summary>Атака игнорирует защиту игрока.</summary>
    public class IgnoreDefenseAbility : ISpecialAbility
    {
        public string Description => "игнорирует защиту";

        public void Apply(AttackContext attack, IRandomSource random)
        {
            attack.IgnoresDefense = true;
        }
    }
}
