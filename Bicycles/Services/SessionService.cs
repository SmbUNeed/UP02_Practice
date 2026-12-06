using Bicycles.Models;
using Bicycles.ViewModels;

namespace Bicycles.Services;

public static class SessionService
{
    private static User? _currentUser = null;
    public static User? CurrentUser { get => _currentUser; set { _currentUser = value; MainViewModel.OnUserChanged(); } }
    public static bool IsLoggedIn() => CurrentUser != null;

}
