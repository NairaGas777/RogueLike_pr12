using System;
using RogueLike.Models.Items;

namespace RogueLike.Models.Characters
{
    /// <summary>
    /// Игрок: здоровье (из Character), одно оружие и одни доспехи.
    /// Получением урона от монстров не занимается — это делает CombatService.
    /// </summary>
    public class Player : Character
    {
        public const int StartingHp = 200;

        public Player(Weapon weapon, Armor armor) : base("Герой", StartingHp, "player.png")
        {
            Weapon = weapon ?? throw new ArgumentNullException(nameof(weapon));
            Armor = armor ?? throw new ArgumentNullException(nameof(armor));
        }

        public Weapon Weapon { get; private set; }
        public Armor Armor { get; private set; }

        /// <summary>Заморожен: следующий ход игрока будет пропущен.</summary>
        public bool IsFrozen { get; set; }

        public void EquipWeapon(Weapon weapon)
        {
            Weapon = weapon ?? throw new ArgumentNullException(nameof(weapon));
        }

        public void EquipArmor(Armor armor)
        {
            Armor = armor ?? throw new ArgumentNullException(nameof(armor));
        }
    }
}
