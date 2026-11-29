using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Controls;
using Bicycles.Services;
using Bicycles.Views;

namespace Bicycles.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private UserControl _currentView = null!;
    public UserControl CurrentView { get => _currentView; private set
        {
            OnPropertyChanged(nameof(CurrentView));
            _currentView = value;
        } }
    private Stack<UserControl> BackStack = new Stack<UserControl>();
    public MainViewModel()
    {
        NavigationService.Navigate = control =>
        {
            CurrentView = control;
            BackStack.Push(control);
        };

        NavigationService.GoBack = () =>
        {
            if (BackStack.Count > 1)
            {
                BackStack.Pop();
                CurrentView = BackStack.Peek(); 
            }
        };

        NavigationService.Navigate(new AuthView(false));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
