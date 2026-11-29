using Bicycles.ViewModels;
using System.Windows.Controls;

namespace Bicycles.Views
{
    /// <summary>
    /// Логика взаимодействия для OrderView.xaml
    /// </summary>
    public partial class OrderView : UserControl
    {
        public OrderView(List<CartItemViewModel> cartItems)
        {
            DataContext = new OrderViewModel(cartItems);
            InitializeComponent();
        }
    }
}
