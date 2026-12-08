using Materials.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Materials.Services;

public static class Session
{
    private static User? _currentUser = null;
    public static User? CurrentUser { get => _currentUser; set {
        _currentUser = value;
        UserChanged?.Invoke(value);
    } }
    public static bool IsAdmin => CurrentUser?.RoleId == 1;
    public static bool IsGuest => CurrentUser?.RoleId == null;
    public static bool CanFilter => CurrentUser?.RoleId <= 2;
    public static Action<User?> UserChanged = u => { };
}
