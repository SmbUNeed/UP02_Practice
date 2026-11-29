using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Bicycles.Converters;

public class HasDiscountConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null) return Visibility.Collapsed;

        try
        {
            decimal discount = System.Convert.ToDecimal(value);
            return discount > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch
        {
            return Visibility.Collapsed;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
