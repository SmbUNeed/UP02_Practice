using Toys.Services;

namespace Toys.Services;

public static class RoleService
{
    public static bool IsAdmin => SessionService.CurrentUser?.Id == 1;
    public static bool IsManager => SessionService.CurrentUser?.Id == 2;
    public static bool IsUser => SessionService.CurrentUser?.Id == 3;
    public static bool IsGuest => SessionService.CurrentUser == null;
    public static bool CanSearch => IsAdmin || IsManager;
    public static bool Logged => !IsGuest;
    public static bool CanEdit => IsAdmin;
}
