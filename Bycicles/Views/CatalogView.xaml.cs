using Bicycles.ViewModels;
using System.Windows.Controls;

namespace Bicycles.Views
{
    /// <summary>
    /// Логика взаимодействия для CatalogView.xaml
    /// </summary>
    public partial class CatalogView : UserControl
    {
        public CatalogView()
        {
            InitializeComponent();
            DataContext = new CatalogViewModel();
        }
    }
}
