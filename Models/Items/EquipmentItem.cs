using RogueLike.Models.Characters;

namespace RogueLike.Models.Items
{
    /// <summary>
    /// Экипировка (оружие или доспех): её можно надеть вместо текущей.
    /// Каждый наследник сам знает, в какой «слот» игрока он надевается.
    /// </summary>
    public abstract class EquipmentItem : Item
    {
        protected EquipmentItem(string name, string imageFile) : base(name, imageFile) { }

        /// <summary>Надеть предмет на игрока (заменив текущий в этом слоте).</summary>
        public abstract void EquipTo(Player player);

        /// <summary>Что игрок носит сейчас в том же слоте (для сравнения).</summary>
        public abstract EquipmentItem GetEquippedBy(Player player);
    }
}
