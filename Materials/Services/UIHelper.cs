using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Materials.Services;

public static class UIHelper
{
    public static StackPanel InputPair(string label, string propertyName)
    {
        var tbl = new TextBlock { Text = label };
        var tbx = new TextBox();
        tbx.SetBinding(TextBox.TextProperty, new Binding(propertyName) { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged});

        var sp = new StackPanel();
        sp.Children.Add(tbl);
        sp.Children.Add(tbx);
        return sp;
    }

    public static Button CreateButton(string content, Action<object, RoutedEventArgs> click)
    {
        var btn = new Button { Content = content };
        btn.Click += (s, e) => click(s, e);
        return btn;
    }

    public static bool ErrorIf(bool condition, string message) {
        if (condition) {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        return condition;
    }

    public static ComboBox GetComboBox<T>(List<T> elements, string displayPath, Action<T> setter, T selected) {
        var cb = new ComboBox() { ItemsSource = elements, DisplayMemberPath = displayPath };
        cb.SelectedItem = selected;
        cb.SelectionChanged += (_, _) =>
        {
            if (cb.SelectedItem is T obj)
            {
                setter(obj);
            }
        };
        return cb;
    }

    public static TextBlock TB(string text) => new TextBlock { Text = text };

    public static void AddToSp(StackPanel sp, params UIElement[] elements) {
        foreach (var element in elements) sp.Children.Add(element);
    }
}
