using System.Collections.Generic;
using System.Linq;
using RogueLike.Abilities;

namespace RogueLike.Models.Characters
{
    /// <summary>
    /// Враг (в том числе босс). Характеристики и набор особых способностей.
    /// Как именно способности работают, описано в самих способностях.
    /// </summary>
    public class Enemy : Character
    {
        private readonly List<ISpecialAbility> _abilities;

        public Enemy(string name, int maxHp, int attack, int defense, string imageFile,
                     IEnumerable<ISpecialAbility> abilities, bool isBoss = false)
            : base(name, maxHp, imageFile)
        {
            Attack = attack;
            Defense = defense;
            IsBoss = isBoss;
            _abilities = abilities.ToList();
        }

        public int Attack { get; }
        public int Defense { get; }
        public bool IsBoss { get; }
        public IReadOnlyList<ISpecialAbility> Abilities => _abilities;

        /// <summary>Текст для карточки врага.</summary>
        public string AbilitiesText =>
            _abilities.Count == 0 ? "—" : string.Join(", ", _abilities.Select(a => a.Description));
    }
}
