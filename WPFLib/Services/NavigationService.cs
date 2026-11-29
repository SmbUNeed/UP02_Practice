using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Bicycles.Services
{
    public static class NavigationService
    {
        public static Action<UserControl> Navigate = null!;
        public static Action GoBack = null!;
    }
}
