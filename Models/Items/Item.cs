namespace RogueLike.Models.Items
{
    /// <summary>Любой предмет, который может лежать в сундуке.</summary>
    public abstract class Item
    {
        protected Item(string name, string imageFile)
        {
            Name = name;
            ImageFile = imageFile;
        }

        public string Name { get; }
        public string ImageFile { get; }

        /// <summary>Короткое описание вместе с характеристиками.</summary>
        public abstract string Describe();
    }
}
