using RogueLike.Models.Characters;

namespace RogueLike.Models.Items
{
    public class Weapon : EquipmentItem
    {
        public Weapon(string name, int damage, string imageFile) : base(name, imageFile)
        {
            Damage = damage;
        }

        public int Damage { get; }

        public override void EquipTo(Player player) => player.EquipWeapon(this);

        public override EquipmentItem GetEquippedBy(Player player) => player.Weapon;

        public override string Describe() => $"{Name} (урон {Damage})";
    }
}
