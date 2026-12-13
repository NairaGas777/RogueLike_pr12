using System;
using RogueLike.Abilities;
using RogueLike.Models.Characters;
using RogueLike.Services;

namespace RogueLike.Combat
{
    /// <summary>
    /// Правила боя: кто кого и насколько сильно бьёт. Единственное место,
    /// где считается урон. Игрок и враги про это ничего не знают.
    /// </summary>
    public class CombatService
    {
        public const double DodgeChance = 0.40;   // шанс уклониться при «Защите»
        public const double BlockMin = 0.70;      // блок: 70–100% от защиты
        public const double BlockMax = 1.00;

        private readonly IRandomSource _random;

        public CombatService(IRandomSource random)
        {
            _random = random;
        }

        /// <summary>Атака игрока: оружие минус защита врага, но не меньше 1.</summary>
        public AttackReport PlayerAttack(Player player, Enemy target)
        {
            int damage = Math.Max(1, player.Weapon.Damage - target.Defense);
            target.TakeDamage(damage);

            return new AttackReport
            {
                IsPlayerAttack = true,
                AttackerName = player.Name,
                TargetName = target.Name,
                Damage = damage,
                TargetDied = !target.IsAlive
            };
        }

        /// <summary>Атака врага по игроку с учётом способностей и «Защиты».</summary>
        public AttackReport EnemyAttack(Enemy enemy, Player player, bool playerIsDefending)
        {
            // 1. способности врага дорабатывают атаку (крит, игнор брони, заморозка)
            var attack = new AttackContext(enemy.Attack);
            foreach (var ability in enemy.Abilities)
                ability.Apply(attack, _random);

            var report = new AttackReport
            {
                IsPlayerAttack = false,
                AttackerName = enemy.Name,
                TargetName = player.Name,
                IsCritical = attack.IsCritical
            };

            // 2. защита: 40% шанс полностью уклониться
            if (playerIsDefending && _random.Chance(DodgeChance))
            {
                report.Dodged = true;
                return report;
            }

            // 3. если не уклонился — блок гасит 70–100% характеристики защиты
            int raw = (int)Math.Round(attack.BaseDamage * attack.Multiplier);
            int blocked = 0;
            if (playerIsDefending)
            {
                if (attack.IgnoresDefense)
                {
                    report.ArmorIgnored = true;
                }
                else
                {
                    double factor = _random.NextRange(BlockMin, BlockMax);
                    blocked = Math.Min(raw, (int)Math.Round(player.Armor.Defense * factor));
                }
            }

            int damage = raw - blocked;
            player.TakeDamage(damage);
            if (attack.FreezesTarget)
            {
                player.IsFrozen = true;
                report.TargetFrozen = true;
            }

            report.Damage = damage;
            report.BlockedDamage = blocked;
            report.TargetDied = !player.IsAlive;
            return report;
        }
    }
}
