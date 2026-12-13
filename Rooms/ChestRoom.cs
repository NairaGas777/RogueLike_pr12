using RogueLike.Models.Items;

namespace RogueLike.Rooms
{
    public class ChestRoom : Room
    {
        public ChestRoom(Item content)
        {
            Content = content;
        }

        public Item Content { get; }
        public bool IsOpened { get; private set; }

        public Item Open()
        {
            IsOpened = true;
            return Content;
        }

        public override bool IsResolved => IsOpened;
    }
}
