using RogueLike.Models.Items;

namespace RogueLike.Services
{
    /// <summary>Создаёт предметы: стартовое снаряжение и случайные находки из сундука.</summary>
    public class ItemFactory
    {
        // Предметы неизменяемые, поэтому один экземпляр можно выдавать много раз.
        private static readonly Weapon[] Weapons =
        {
            new Weapon("Ржавый кинжал", 12, "dagger.png"),
            new Weapon("Короткий меч", 15, "sword.png"),
            new Weapon("Длинный меч", 18, "sword.png"),
            new Weapon("Боевой топор", 21, "axe.png"),
            new Weapon("Кузнечный молот", 25, "hammer.png"),
        };

        private static readonly Armor[] Armors =
        {
            new Armor("Тряпичная роба", 1, "robe.png"),
            new Armor("Кожаная броня", 3, "leather.png"),
            new Armor("Кольчуга", 5, "mail.png"),
            new Armor("Стальные латы", 8, "plate.png"),
            new Armor("Доспех стража", 11, "plate.png"),
        };

        private readonly IRandomSource _random;

        public ItemFactory(IRandomSource random)
        {
            _random = random;
        }

        public Weapon CreateStartingWeapon() => Weapons[0];

        public Armor CreateStartingArmor() => Armors[0];

        /// <summary>Из сундука с равным шансом выпадает зелье, оружие или доспех.</summary>
        public Item CreateRandomItem()
        {
            switch (_random.Next(0, 3))
            {
                case 0: return new HealthPotion();
                case 1: return _random.Pick(Weapons);
                default: return _random.Pick(Armors);
            }
        }
    }
}
