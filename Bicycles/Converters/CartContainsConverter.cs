using Bicycles.Models;
using Bicycles.ViewModels;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Bicycles.Converters
{
    public class CartContainsConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool isInCart = false;
            if (values[0] is Product product && values[1] is IEnumerable<CartItemViewModel> cartItems)
            {
                isInCart = cartItems.Any(c => c.ProductId == product.Id);
            }

            bool showWhenInCart = parameter?.ToString() == "InCart";

            return (isInCart == showWhenInCart) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}