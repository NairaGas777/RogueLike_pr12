namespace RogueLike.Combat
{
    /// <summary>Итог одной атаки: только данные, без логики.</summary>
    public class AttackReport
    {
        public bool IsPlayerAttack { get; set; }
        public string AttackerName { get; set; }
        public string TargetName { get; set; }

        public int Damage { get; set; }
        public int BlockedDamage { get; set; }

        public bool Dodged { get; set; }
        public bool IsCritical { get; set; }
        public bool ArmorIgnored { get; set; }
        public bool TargetFrozen { get; set; }
        public bool TargetDied { get; set; }
    }
}
