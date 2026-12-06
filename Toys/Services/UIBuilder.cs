using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Toys.Services;

public static class UIBuilder
{
    public static Button GetBtn(string content, Action<object, RoutedEventArgs> click)
    {
        var btn = new Button { Content = content };
        btn.Click += (s, e) => click(s, e);
        return btn;
    }
    public static StackPanel InputPair(string label, string property, int strings = 1)
    {
        var block = new TextBlock { Text = label };
        var box = new TextBox();
        box.SetBinding(
            TextBox.TextProperty,
            new Binding(property)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });
        box.Height *= strings;

        var sp = new StackPanel();
        sp.Children.Add(block);
        sp.Children.Add(box);
        return sp;
    }

    public static StackPanel Combo<T, TProp>(string label, List<T> elements, string path, Expression<Func<TProp>> targetProperty) {
        if (targetProperty.Body is not MemberExpression member)
            throw new ArgumentException("Ожидалось свойство", nameof(targetProperty));

        var currentValue = targetProperty.Compile()();

        var valueParam = System.Linq.Expressions.Expression.Parameter(typeof(TProp), "val");
        var setter = System.Linq.Expressions.Expression.Lambda<Action<TProp>>(
            System.Linq.Expressions.Expression.Assign(member, valueParam),
            valueParam
        ).Compile();

        var sp = new StackPanel();
        sp.Children.Add(new TextBlock { Text = label });

        var cb = new ComboBox
        {
            ItemsSource = elements,
            DisplayMemberPath = path,
            SelectedItem = currentValue
        };

        cb.SelectionChanged += (_, _) => {
            if (cb.SelectedItem is TProp obj)
                setter(obj);
        };

        sp.Children.Add(cb);
        return sp;
    }

    public static void AddToStackPanel(StackPanel sp, params UIElement[] elements)
    {
        foreach (UIElement element in elements) sp.Children.Add(element);
    }

    public static Binding CreateBinding(string propertyName, BindingMode mode = BindingMode.OneWay, UpdateSourceTrigger trigger = UpdateSourceTrigger.PropertyChanged) {
        return new Binding(propertyName)
        {
            Mode = mode,
            UpdateSourceTrigger = trigger
        };
    }

    public static Border InBorder(UIElement element)
    {
        var border = new Border();
        border.BorderBrush = System.Windows.Media.Brushes.Black;
        border.BorderThickness = new Thickness(1);
        border.Margin = new Thickness(1);
        border.Child = element;
        return border;
    }
}
