using Bicycles.Models;
using System.Globalization;
using System.Windows.Data;

namespace Bicycles.Converters;

public class FinalPriceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Product product)
        {
            try
            {
                decimal discount = System.Convert.ToDecimal(product.Discount);

                if (discount > 0)
                {
                    return product.Price * (1 - discount / 100m);
                }

                return product.Price;
            }
            catch
            {
                return product.Price;
            }
        }
        return 0m;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
