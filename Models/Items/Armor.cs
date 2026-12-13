using RogueLike.Models.Characters;

namespace RogueLike.Models.Items
{
    public class Armor : EquipmentItem
    {
        public Armor(string name, int defense, string imageFile) : base(name, imageFile)
        {
            Defense = defense;
        }

        public int Defense { get; }

        public override void EquipTo(Player player) => player.EquipArmor(this);

        public override EquipmentItem GetEquippedBy(Player player) => player.Armor;

        public override string Describe() => $"{Name} (защита {Defense})";
    }
}
