using System.Collections.Generic;
using RogueLike.Abilities;
using RogueLike.Models.Characters;

namespace RogueLike.Services
{
    /// <summary>Создаёт врагов и боссов по таблицам из задания.</summary>
    public class EnemyFactory
    {
        // базовые характеристики рас
        private const int GoblinHp = 30, GoblinAttack = 12, GoblinDefense = 3;
        private const int SkeletonHp = 40, SkeletonAttack = 10, SkeletonDefense = 5;
        private const int MageHp = 25, MageAttack = 15, MageDefense = 2;

        private readonly IRandomSource _random;

        public EnemyFactory(IRandomSource random)
        {
            _random = random;
        }

        public Enemy CreateRandomEnemy()
        {
            switch (_random.Next(0, 3))
            {
                case 0: return CreateGoblin();
                case 1: return CreateSkeleton();
                default: return CreateMage();
            }
        }

        public Enemy CreateRandomBoss()
        {
            switch (_random.Next(0, 4))
            {
                case 0: return CreateVvg();
                case 1: return CreateKovalsky();
                case 2: return CreateArchimage();
                default: return CreatePestov();
            }
        }

        // ---------- обычные враги ----------

        public Enemy CreateGoblin() =>
            new Enemy("Гоблин", GoblinHp, GoblinAttack, GoblinDefense, "goblin.png",
                      new ISpecialAbility[] { new CriticalStrikeAbility(0.20) });

        public Enemy CreateSkeleton() =>
            new Enemy("Скелет", SkeletonHp, SkeletonAttack, SkeletonDefense, "skeleton.png",
                      new ISpecialAbility[] { new IgnoreDefenseAbility() });

        public Enemy CreateMage() =>
            new Enemy("Маг", MageHp, MageAttack, MageDefense, "mage.png",
                      new ISpecialAbility[] { new FreezeAbility(0.15) });

        // ---------- боссы (множители к характеристикам расы) ----------

        // ВВГ: Гоблин, HP ×2.0, атака ×1.5, защита ×1.2, +10% к шансу крита
        public Enemy CreateVvg() =>
            Boss("ВВГ", GoblinHp, GoblinAttack, GoblinDefense, 2.0, 1.5, 1.2, "boss_vvg.png",
                 new CriticalStrikeAbility(0.20 + 0.10));

        // Ковальский: Скелет, HP ×2.5, атака ×1.3, защита ×1.4
        public Enemy CreateKovalsky() =>
            Boss("Ковальский", SkeletonHp, SkeletonAttack, SkeletonDefense, 2.5, 1.3, 1.4, "boss_kovalsky.png",
                 new IgnoreDefenseAbility());

        // Архимаг C++: Маг, HP ×1.8, атака ×1.6, защита ×1.1, +10% к шансу заморозки
        public Enemy CreateArchimage() =>
            Boss("Архимаг C++", MageHp, MageAttack, MageDefense, 1.8, 1.6, 1.1, "boss_archimage.png",
                 new FreezeAbility(0.15 + 0.10));

        // Пестов С--: Скелет, HP ×1.3, атака ×1.8, защита ×0.6, +15% шанс заморозки
        public Enemy CreatePestov() =>
            Boss("Пестов С--", SkeletonHp, SkeletonAttack, SkeletonDefense, 1.3, 1.8, 0.6, "boss_pestov.png",
                 new IgnoreDefenseAbility(), new FreezeAbility(0.15));

        private static Enemy Boss(string name, int hp, int attack, int defense,
                                  double hpMul, double attackMul, double defenseMul,
                                  string image, params ISpecialAbility[] abilities)
        {
            return new Enemy(name,
                             Scale(hp, hpMul), Scale(attack, attackMul), Scale(defense, defenseMul),
                             image, abilities, isBoss: true);
        }

        private static int Scale(int value, double multiplier) =>
            (int)System.Math.Round(value * multiplier, System.MidpointRounding.AwayFromZero);
    }
}
