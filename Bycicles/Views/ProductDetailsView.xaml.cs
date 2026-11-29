using Bicycles.Models;
using Bicycles.ViewModels;
using System.Windows.Controls;

namespace Bicycles.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductDetailsView.xaml
    /// </summary>
    public partial class ProductDetailsView : UserControl
    {
        public ProductDetailsView(int? productId, Action<Product> onCreate, Action? onChanges = null)
        {
            DataContext = new ProductDetailsViewModel(productId, onCreate, onChanges);
            InitializeComponent();
        }
    }
}
