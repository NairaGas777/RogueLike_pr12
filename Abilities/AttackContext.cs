namespace RogueLike.Abilities
{
    /// <summary>
    /// «Черновик» одной атаки врага. Способности по очереди меняют его
    /// (усиливают урон, отключают защиту, добавляют заморозку), а потом
    /// боевая система применяет итог к игроку.
    /// </summary>
    public class AttackContext
    {
        public AttackContext(int baseDamage)
        {
            BaseDamage = baseDamage;
        }

        public int BaseDamage { get; }
        public double Multiplier { get; set; } = 1.0;
        public bool IgnoresDefense { get; set; }
        public bool IsCritical { get; set; }
        public bool FreezesTarget { get; set; }
    }
}
