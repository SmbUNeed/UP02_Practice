using System;
using System.Collections.Generic;
using System.Text;
using Bicycles.Models;

namespace Bicycles.Services;

public static class SessionService
{
    public static User? CurrentUser;
    public static bool IsLoggedIn() => CurrentUser != null;
}
