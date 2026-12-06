using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using Toys.Models;

namespace Toys.Converters;

public class RowBackgroundConverter : IValueConverter
{
    public object Convert(object value, Type type, object parameter, System.Globalization.CultureInfo culture) {
        if (value is Product product) {
            if (product.Stock == 0) return Brushes.LightBlue;
            if (product.Discount > 17) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFDEAD"));
        }
        return Brushes.White;
    }

    public object ConvertBack(object value, Type type, object parameter, System.Globalization.CultureInfo culture) => throw new NotImplementedException();
}
