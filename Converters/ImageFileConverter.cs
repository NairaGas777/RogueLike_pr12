using System;
using System.Globalization;
using System.Windows.Data;

namespace RogueLike.Converters
{
    /// <summary>В XAML превращает имя файла ("goblin.png") в картинку.</summary>
    public class ImageFileConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => ImageStore.Get(value as string);

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
