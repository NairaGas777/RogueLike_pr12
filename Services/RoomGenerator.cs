using System.Collections.Generic;
using RogueLike.Models.Characters;
using RogueLike.Rooms;

namespace RogueLike.Services
{
    /// <summary>Решает, что ждёт игрока на этаже: сундук, враги или босс.</summary>
    public class RoomGenerator
    {
        public const int BossEveryNFloors = 10;
        public const double ChestChance = 0.5;
        public const int MinEnemies = 1;
        public const int MaxEnemies = 3;

        private readonly IRandomSource _random;
        private readonly EnemyFactory _enemies;
        private readonly ItemFactory _items;

        public RoomGenerator(IRandomSource random, EnemyFactory enemies, ItemFactory items)
        {
            _random = random;
            _enemies = enemies;
            _items = items;
        }

        public Room Generate(int floor)
        {
            if (floor % BossEveryNFloors == 0)
                return new EnemyRoom(new[] { _enemies.CreateRandomBoss() });

            if (_random.Chance(ChestChance))
                return new ChestRoom(_items.CreateRandomItem());

            int count = _random.Next(MinEnemies, MaxEnemies + 1);
            var group = new List<Enemy>();
            for (int i = 0; i < count; i++)
                group.Add(_enemies.CreateRandomEnemy());
            return new EnemyRoom(group);
        }
    }
}
