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
using Toys.Services;

namespace Toys.Views
{
    /// <summary>
    /// Логика взаимодействия для OrderEditPage.xaml
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private bool _isCreate = false;
        public Order Order;
        private Action _onBack;
        private ToysContext _context;
        public OrderEditPage(Order? order, Action onBack)
        {
            _context = App.Context;
            _onBack = onBack;

            if (order == null)
            {
                order = new Order();
                _isCreate = true;
            }

            Order = order;

            DataContext = Order;

            InitializeComponent();

            Init();
        }

        private void Init(){
            UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Артикул", nameof(Order.Article)));
            UIBuilder.AddToStackPanel(EditSp, UIBuilder.Combo("Статус заказа",
                _context.OrderStatuses.ToList(),
                nameof(OrderStatus.Name),
                () => Order.OrderStatus));
            UIBuilder.AddToStackPanel(EditSp, UIBuilder.Combo("Адрес пункта выдачи",
                _context.OrderPoints.ToList(),
                nameof(OrderPoint.Address),
                () => Order.OrderPoint));
            UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Дата заказа", nameof(Order.OrderDate)));
            UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Дата доставки", nameof(Order.DeliveryDate)));

            var bSave = UIBuilder.GetBtn(_isCreate ? "Добавить" : "Сохранить",
            (s, e) =>
                {
                    try
                    {
                        if (_isCreate) _context.Add(Order);
                        _context.SaveChanges();
                        MessageBox.Show("Сохранено");
                        _onBack?.Invoke();
                        NavigationService.GoBack();
                    }
                    catch (DbUpdateException ex)
                    {
                        MessageBox.Show("Ошибка БД: " + ex.InnerException);
                        return;
                    }
                }
            );

            ButtonsSp.Children.Add(bSave);

            if (!_isCreate)
            {
                var bDelete = UIBuilder.GetBtn("Удалить",
                    (s, e) =>
                    {
                        try
                        {
                            if (_isCreate) return;
                            if (SessionService.WarnBox("Вы точно хотите удалить заказ?") != MessageBoxResult.Yes) return;
                            _context.Remove(Order);
                            _onBack?.Invoke();
                            NavigationService.GoBack();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                            return;
                        }
                    }
                );
                ButtonsSp.Children.Add(bDelete);
            }
        }
    }
}
