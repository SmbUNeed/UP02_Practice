using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using Toys.Models;

namespace Toys.Services;

public static class SessionService
{
    private static User? _currentUser = null;
    public static User? CurrentUser { 
        get => _currentUser; 
        set { 
            _currentUser = value; 
            OnUserChanged?.Invoke(_currentUser); 
            }  }
    public static Action<User?>? OnUserChanged = null;

    public static MessageBoxResult WarnBox(string message) {
        return MessageBox.Show(message, "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
    }
}
