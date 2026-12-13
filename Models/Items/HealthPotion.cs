using RogueLike.Models.Characters;

namespace RogueLike.Models.Items
{
    /// <summary>Зелье восстановления: мгновенно полностью лечит игрока.</summary>
    public class HealthPotion : Item, IConsumable
    {
        public HealthPotion() : base("Зелье восстановления", "potion.png") { }

        public void Use(Player player) => player.Heal(player.MaxHp);

        public override string Describe() => "Зелье восстановления (полностью лечит)";
    }
}
