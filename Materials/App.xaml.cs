using Materials.Models;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.Windows;
using Bicycles.Services;

namespace Materials
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            AppConfig.AppName = "Магазин стройматериалов";
            AppConfig.DbContext = new MaterialsContext(new DbContextOptions<MaterialsContext>());
        }
    }

}
