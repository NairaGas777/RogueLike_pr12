using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;

namespace RogueLike.Converters
{
    /// <summary>Загружает картинки из папки Assets и запоминает их, чтобы не читать повторно.</summary>
    public static class ImageStore
    {
        private static readonly Dictionary<string, BitmapImage> Cache = new Dictionary<string, BitmapImage>();

        public static BitmapImage Get(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return null;

            if (!Cache.TryGetValue(fileName, out BitmapImage image))
            {
                image = new BitmapImage(new Uri($"pack://application:,,,/Assets/{fileName}", UriKind.Absolute));
                Cache[fileName] = image;
            }
            return image;
        }
    }
}
