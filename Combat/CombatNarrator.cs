namespace RogueLike.Combat
{
    /// <summary>Превращает итог атаки в строчку для журнала событий.</summary>
    public static class CombatNarrator
    {
        public static string Describe(AttackReport r)
        {
            if (r.IsPlayerAttack)
            {
                string text = $"Вы атакуете: {r.TargetName} получает {r.Damage} урона.";
                if (r.TargetDied) text += $" {r.TargetName} повержен!";
                return text;
            }

            if (r.Dodged)
                return $"{r.AttackerName} атакует, но вы ловко уклоняетесь!";

            string result = r.AttackerName + " атакует" + (r.IsCritical ? " (КРИТ!)" : "")
                            + $" и наносит вам {r.Damage} урона";
            if (r.BlockedDamage > 0) result += $" (блок поглотил {r.BlockedDamage})";
            else if (r.ArmorIgnored) result += " (броня проигнорирована)";
            result += ".";
            if (r.TargetFrozen) result += " Вы заморожены и пропустите следующий ход!";
            return result;
        }
    }
}
