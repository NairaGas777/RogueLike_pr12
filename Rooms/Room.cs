namespace RogueLike.Rooms
{
    /// <summary>Комната на этаже: либо бой с врагами, либо сундук.</summary>
    public abstract class Room
    {
        /// <summary>Комната пройдена, можно идти дальше.</summary>
        public abstract bool IsResolved { get; }
    }
}
