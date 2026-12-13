using RogueLike.Services;

namespace RogueLike.Abilities
{
    /// <summary>Особая способность врага. Каждая реализация — отдельный класс.</summary>
    public interface ISpecialAbility
    {
        string Description { get; }

        void Apply(AttackContext attack, IRandomSource random);
    }
}
