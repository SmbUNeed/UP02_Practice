using Bicycles.ViewModels;
using System.Windows.Controls;

namespace Bicycles.Views
{
    /// <summary>
    /// Логика взаимодействия для ManageOrdersView.xaml
    /// </summary>
    public partial class ManageOrdersView : UserControl
    {
        public ManageOrdersView()
        {
            DataContext = new ManageOrdersViewModel();
            InitializeComponent();
        }
    }
}
