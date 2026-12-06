using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Bicycles.Converters;

public class HasDiscountConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null) return Visibility.Collapsed;

        try
        {
            decimal discount = System.Convert.ToDecimal(value);
            return discount > 15 ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B")) : Brushes.White;
        }
        catch
        {
            return Brushes.White;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
