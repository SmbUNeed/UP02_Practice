using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Configuration;
using System.Data;
using System.Windows;
using Toys.Models;

namespace Toys
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static readonly ToysContext Context;
        static App() {
            Context = new ToysContext(
                new DbContextOptionsBuilder<ToysContext>()
                    .UseSqlServer("Data Source=artemiy;Initial Catalog=Toys;Integrated Security=True;Trust Server Certificate=True")
                    .Options
            );
        }
    }
}
