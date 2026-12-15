using Bicycles.Models;
using Bicycles.Services;
using Bicycles.Views;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Bicycles.ViewModels;

public class ManageOrdersViewModel : INotifyPropertyChanged
{
    public ObservableCollection<OrderListViewModel> Orders { get; set; } = [];
    private OrderListViewModel? _selectedOrder;
    public OrderListViewModel? SelectedOrder { get => _selectedOrder; set { _selectedOrder = value; OpenOrderDetails(_selectedOrder); } }
    private readonly ICoreDbContext _context;

    public bool IsAdmin => SessionService.CurrentUser?.RoleId == 1;

    public ICommand AddOrderCommand { get; }
    public ICommand EditOrderCommand { get; }
    public ICommand DeleteOrderCommand { get; }

    public ManageOrdersViewModel()
    {
        _context = AppConfig.DbContext;
        LoadOrders();
        AddOrderCommand = new RelayCommand(() =>
        {
            if (!IsAdmin) return;

            var order = new OrderListViewModel(new Order { Id = 0, OrderDate = DateTime.Now, DeliveryDate = DateTime.Now.AddDays(2) }, true);

            var odv = new OrderDetailsView
            {
                DataContext = order
            };
            order.LoadData();
            order.OnChanges = LoadOrders;
            NavigationService.Navigate(odv);
        });

        EditOrderCommand = new RelayCommand(() =>
        {
            if (!IsAdmin) return;
            var odv = new OrderDetailsView
            {
                DataContext = SelectedOrder
            };
            SelectedOrder!.LoadData();
            SelectedOrder.OnChanges = LoadOrders;
            NavigationService.Navigate(odv);
        });

        DeleteOrderCommand = new RelayCommand<OrderListViewModel>((param) =>
        {
            if (!IsAdmin || SelectedOrder == null) return;
            if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Orders.Remove(SelectedOrder.Order);
                _context.SaveChanges();
                LoadOrders();
            }
        });
    }

    public ICommand OpenOrderDetailsCommand = null!;

    private void LoadOrders()
    {
        var orders = _context.Orders.Include(o => o.OrderPoint).Include(o => o.OrderStatus).Select(o => new OrderListViewModel(o)).ToList();

        OpenOrderDetailsCommand = new RelayCommand<OrderListViewModel>(OpenOrderDetails);

        Orders.Clear();
        foreach (var order in orders)
            Orders.Add(order);
        OnPropertyChanged(nameof(Orders));
    }

    private void OpenOrderDetails(OrderListViewModel? order)
    {
        if (order == null) return;

        var odv = new OrderDetailsView
        {
            DataContext = order
        };
        order.OnChanges = LoadOrders;
        NavigationService.Navigate(odv);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}