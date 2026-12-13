using System;

namespace RogueLike.Models.Characters
{
    /// <summary>
    /// Базовый класс любого существа в игре. Отвечает только за своё здоровье:
    /// хранить его, уменьшать и восстанавливать. Сколько именно урона получить,
    /// решает боевая система (CombatService), а не само существо.
    /// </summary>
    public abstract class Character
    {
        protected Character(string name, int maxHp, string imageFile)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
            ImageFile = imageFile;
        }

        public string Name { get; }
        public int MaxHp { get; }
        public int Hp { get; private set; }
        public string ImageFile { get; }
        public bool IsAlive => Hp > 0;

        public void TakeDamage(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Hp = Math.Max(0, Hp - amount);
        }

        public void Heal(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Hp = Math.Min(MaxHp, Hp + amount);
        }
    }
}
