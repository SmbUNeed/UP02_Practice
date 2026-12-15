using Bicycles.Models;
using Bicycles.Services;
using Bicycles.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Bicycles.ViewModels;

public class OrderViewModel : INotifyPropertyChanged
{
    private readonly ICoreDbContext _context;
    public ObservableCollection<CartItemViewModel> CartItems { get; }
    public List<OrderPoint> PickupPoints { get; }
    public List<OrderStatus> StatusesList { get; set; }
    public List<OrderPoint> PickupPointsList { get; set; }

    private OrderPoint? _selectedPickupPoint;
    public OrderPoint? SelectedPickupPoint
    {
        get => _selectedPickupPoint;
        set
        {
            _selectedPickupPoint = value;
            OnPropertyChanged();
        }
    }

    private OrderStatus? _selectedStatus;
    public OrderStatus? SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            _selectedStatus = value;
            OnPropertyChanged();
        }
    }

    private DateTime? _deliveryDate;
    public DateTime? DeliveryDate
    {
        get => _deliveryDate;
        set
        {
            _deliveryDate = value;
            OnPropertyChanged();
        }
    }

    public decimal TotalAmount { get; }

    public ICommand SubmitOrderCommand { get; }

    public OrderViewModel(List<CartItemViewModel> cartItems)
    {
        _context = AppConfig.DbContext;

        CartItems = new ObservableCollection<CartItemViewModel>(cartItems);
        TotalAmount = CartItems.Sum(x => x.Total);
        SubmitOrderCommand = new RelayCommand(ExecuteSubmit);

        PickupPoints = _context.OrderPoints.ToList();
    }

    private void ExecuteSubmit()
    {
        var order = new Order
        {
            OrderDate = DateTime.Now,
            DeliveryDate = _deliveryDate ?? DateTime.Now.AddDays(2),
            OrderPoint = _selectedPickupPoint,
            User = SessionService.CurrentUser,
            OrderStatus = _context.OrderStatuses.Find(1),
            OrderProducts = []
        };
        _context.Orders.Add(order);
        _context.SaveChanges();

        order.OrderProducts = CartItems.Select(c => new OrderProduct
        {
            Order = order,
            ProductId = c.ProductId,
            Quantity = c.Quantity,
        }).ToList();

        _context.SaveChanges();

        MessageBox.Show("Заказ создан");

        NavigationService.Navigate(new CatalogView());
    }

    public void Load()
    {

    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}