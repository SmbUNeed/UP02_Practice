    using System.Globalization;
using System.Windows.Data;

namespace Bicycles.Converters;

public class RowBackgroundConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Models.Product product)
        {
            if (product.Stock <= 0)
                return System.Windows.Media.Brushes.LightGray;

            if (product.Discount > 15m)
                return new System.Windows.Media.BrushConverter().ConvertFromInvariantString("#483D8B")!;

            return System.Windows.Media.Brushes.Transparent;
        }
        return System.Windows.Media.Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
