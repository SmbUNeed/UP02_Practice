using Bicycles.Models;
using Bicycles.Services;
using Bicycles.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace Bicycles.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    public string UserFullname { get => SessionService.CurrentUser?.Fullname ?? "Гость"; }
    public static Action OnUserChanged = () => { };
    private UserControl _currentView = null!;
    public UserControl CurrentView
    {
        get => _currentView; private set
        {
            _currentView = value;

            OnPropertyChanged(nameof(CurrentView));
        }
    }
    public Action<UserControl> Navigated = u => { };
    private Stack<UserControl> BackStack = new Stack<UserControl>();
    public static Action GoCatalog = () => NavigationService.Navigate(new CatalogView());
    public static Action GoLogin = () => NavigationService.Navigate(new AuthView(false));
    public static Action<Order> GoOrder = o => NavigationService.Navigate(new OrderDetailsView());
    public MainViewModel()
    {
        OnUserChanged += () => OnPropertyChanged(nameof(UserFullname));
        NavigationService.Navigate = control =>
        {
            CurrentView = control;
            Navigated?.Invoke(control);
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

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
