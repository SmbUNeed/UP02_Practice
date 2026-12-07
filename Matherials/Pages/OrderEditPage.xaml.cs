using Materials.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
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
using static Materials.Services.UIHelper;

namespace Materials.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderEditPage.xaml
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private bool _isCreate = false;
        public Order Order { get; set; }
        private Action _after;
        public OrderEditPage(Order? o, Action after)
        {
            InitializeComponent();

            if (o == null) _isCreate = true;
            Order = o ?? new Order();

            _after = after;

            DataContext = Order;

            Init();
        }

        private void Init() {
            var btnSp = new StackPanel { Orientation = Orientation.Horizontal };
            AddToSp(btnSp,
                CreateButton("Удалить", (_,_) => Delete()),
                CreateButton("Сохранить", (_,_) => Save()),
                CreateButton("Отмена", (_,_) => NavigationService.GoBack())
            );

            var dp1 = new DatePicker();
            dp1.SetBinding(DatePicker.SelectedDateProperty, new Binding(nameof(Order.OrderDate)) { Mode = BindingMode.TwoWay });
            dp1.SelectedDate = Order.OrderDate;

            var dp2 = new DatePicker();
            dp2.SetBinding(DatePicker.SelectedDateProperty, new Binding(nameof(Order.DeliveryDate)) { Mode = BindingMode.TwoWay });
            dp2.SelectedDate = Order.DeliveryDate;

            AddToSp(EditSp,
                InputPair("Артикул", nameof(Order.Article)),
                InputPair("Код выдачи", nameof(Order.PickupCode)),
                TB("Дата заказа"),
                dp1,
                TB("Дата доставки"),
                dp2,
                TB("Адрес пункта выдачи"),
                GetComboBox(App.Context.OrderPoints.ToList(), nameof(OrderPoint.Address), op => Order.OrderPoint = op, Order.OrderPoint),
                TB("Статус"),
                GetComboBox(App.Context.OrderStatuses.ToList(), nameof(OrderStatus.Name), s => Order.OrderStatus = s, Order.OrderStatus)
            );
        }

        private void Save() {
            if (_isCreate) {
                App.Context.Add(Order);
            }
            try {
                App.Context.SaveChanges();
                MessageBox.Show("Заказ сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                _after();
                NavigationService.GoBack();
            }
            catch (DbException ex) {
                MessageBox.Show("Ошибка базы данных: " + ex.InnerException, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete() {
            if (_isCreate)
            {
                return;
            }
            try
            {
                if (MessageBox.Show("Вы точно хотите удалить заказ?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
                App.Context.Remove(Order);
                App.Context.SaveChanges();
                _after();
                NavigationService.GoBack();
            }
            catch (DbException ex)
            {
                MessageBox.Show("Ошибка базы данных: " + ex.InnerException, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
