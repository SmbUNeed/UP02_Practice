using Bicycles.Models;
using Bicycles.Services;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace Bicycles
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            AppConfig.AppName = "Магазин велосипедов";
            var options = new DbContextOptionsBuilder<BicyclesContext>()
                .UseSqlServer("Data Source=ARTEMIY;Initial Catalog=Bicycles;Integrated Security=True;Trust Server Certificate=True")
                .Options;

            AppConfig.DbContext = new BicyclesContext(options);
            var mw = new MainWindow();
            mw.Show();
        }
    }

}
