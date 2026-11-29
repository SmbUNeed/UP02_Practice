using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.Windows;
using Toys.Models;
using Bicycles.Services;

namespace Toys
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App() {
            AppConfig.AppName = "Магазин игрушек";
            AppConfig.DbContext = new ToysContext(new DbContextOptions<ToysContext>());
        }
    }

}
