using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Bicycles.ViewModels;

namespace Bicycles.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductDetailsView.xaml
    /// </summary>
    public partial class ProductDetailsView : UserControl
    {
        public ProductDetailsView(int? productId)
        {
            DataContext = new ProductDetailsViewModel(productId);
            InitializeComponent();
        }
    }
}
