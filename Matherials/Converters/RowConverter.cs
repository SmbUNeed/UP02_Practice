using Materials.Models;
using System.Windows.Data;
using System.Windows.Media;

namespace Materials.Converters;

public class RowConverter : IValueConverter
{
    public object Convert(object value, Type type, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is Product p)
        {
            if (p.Stock <= 0) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#87CEEB"));
            if (p.Discount > 12) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F4A460"));
            return Brushes.White;
        }
        return new { };
    }

    public object ConvertBack(object value, Type type, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
