using Bicycles.ViewModels;
using Bicycles.Views;
using System.Windows;
using System.Windows.Navigation;

namespace Bicycles
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Title = "Авторизация";
            var mvm = new MainViewModel();
            mvm.Navigated += (uc) => {
                if (uc is AuthView) Title = "Авторизация";
                else if (uc is CatalogView) Title = "Каталог";
                else if (uc is ManageOrdersView) Title = "Список заказов";
                else if (uc is OrderDetailsView) Title = "Заказ";
                else if (uc is OrderView) Title = "Заказ";
                else if (uc is ProductDetailsView) Title = "Товар";
            };
            DataContext = mvm;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainViewModel.GoCatalog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainViewModel.GoLogin();
        }
    }
}
