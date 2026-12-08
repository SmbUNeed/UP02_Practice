using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Materials.Converters;

public class ISConverter : IValueConverter
{
    public object Convert(object value, Type type, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is string imgPath)
        {
            if (string.IsNullOrEmpty(imgPath)) 
                return Path.Combine("/Images", "picture.png");
            if (!File.Exists(imgPath) && Path.IsPathRooted(imgPath)) return Path.Combine("/Images", "picture.png");
            if (Path.IsPathRooted(imgPath)) return Bitmap(imgPath);
            return Path.Combine("/Images", imgPath);
        }
        return Path.Combine("/Images", "picture.png");
    }

    public object ConvertBack(object value, Type type, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    private BitmapImage Bitmap(string imgPath) {
        try {
            var im = new BitmapImage();
            im.BeginInit();
            im.UriSource = new Uri(imgPath);
            im.CacheOption = BitmapCacheOption.OnLoad;
            im.EndInit();
            im.Freeze();
            return im;
        } catch { return new BitmapImage(); }
    }
}
