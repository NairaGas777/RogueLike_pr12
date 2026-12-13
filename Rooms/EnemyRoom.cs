using System.Collections.Generic;
using System.Linq;
using RogueLike.Models.Characters;

namespace RogueLike.Rooms
{
    public class EnemyRoom : Room
    {
        public EnemyRoom(IEnumerable<Enemy> enemies)
        {
            Enemies = enemies.ToList();
        }

        public IReadOnlyList<Enemy> Enemies { get; }

        public bool HasBoss => Enemies.Any(e => e.IsBoss);

        public override bool IsResolved => Enemies.All(e => !e.IsAlive);
    }
}
