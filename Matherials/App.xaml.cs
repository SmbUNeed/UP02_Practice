using Materials.Models;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Materials
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static MaterialsContext Context = null!;
        static App() {
            Context = new MaterialsContext(
                new DbContextOptionsBuilder<MaterialsContext>()
                .UseSqlServer("Data Source=ARTEMIY;Initial Catalog=Materials;Integrated Security=True;Trust Server Certificate=True")
                .Options);
        }
    }

}
