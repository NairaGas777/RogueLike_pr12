using RogueLike.Models.Characters;

namespace RogueLike.Models.Items
{
    /// <summary>Предмет, который срабатывает сразу при получении (зелье).</summary>
    public interface IConsumable
    {
        void Use(Player player);
    }
}
