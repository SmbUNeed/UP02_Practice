using Microsoft.EntityFrameworkCore;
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
using Toys.Models;

namespace Toys.Views
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();

            Init();
        }

        private void Init(){
            OrdersList.ItemsSource = App.Context.Orders.Include(nameof(Order.OrderStatus)).Include(nameof(Order.OrderPoint)).ToList();
        }

        private void Selected_Order(object sender, SelectionChangedEventArgs e){
            if (e.AddedItems.Count > 0 && e.AddedItems[0] is Order o)
            {
                NavigationService.Navigate(new OrderEditPage(o, Init));
            }
            OrdersList.SelectedItem = null;
        }
    }
}
