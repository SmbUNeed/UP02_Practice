using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Toys.Converters;

public class ImageSourceConverter : IValueConverter
{
    public object Convert(object value, Type type, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is string imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imagePath);
                if (File.Exists(fullPath))
                {
                    BitmapImage image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.UriSource = new Uri(fullPath);
                    image.EndInit();
                    image.Freeze();
                    return image;
                }
                else return Path.Combine("/Images", imagePath);
            }
            else return "../Images/picture.png";
        }
        return new { };
    }

    public object ConvertBack(object value, Type type, object parameter, System.Globalization.CultureInfo culture) => throw new NotImplementedException();

}
