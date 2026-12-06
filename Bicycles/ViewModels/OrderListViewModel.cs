using Bicycles.Models;
using Bicycles.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Bicycles.ViewModels;

public class OrderListViewModel
{
    private bool _isCreating;

    public bool IsExistingOrder { get; set; }

    public Action OnChanges = () => { };
    public Order Order { get; set; }

    private ICoreDbContext _context = null!;

    public ObservableCollection<OrderStatus> StatusesList { get; set; } = [];
    public ObservableCollection<OrderPoint> PickupPointsList { get; set; } = [];

    public ICommand SaveCommand { get; set; } = null!;
    public ICommand CancelCommand { get; set; } = null!;
    public ICommand DeleteCommand { get; set; } = null!;

    public OrderListViewModel(Order order, bool isCreating = false)
    {
        Order = order;

        _isCreating = isCreating;
        IsExistingOrder = isCreating;
    }

    public void LoadData()
    {
        _context = AppConfig.DbContext;

        var sl = _context.OrderStatuses.ToList();
        var ppl = _context.OrderPoints.ToList();

        StatusesList.Clear();
        PickupPointsList.Clear();

        foreach (var s in sl) StatusesList.Add(s);
        foreach (var s in ppl) PickupPointsList.Add(s);

        SaveCommand = new RelayCommand(SaveOrder);
        CancelCommand = new RelayCommand(() => NavigationService.GoBack());
        DeleteCommand = new RelayCommand(DeleteOrder, () => IsExistingOrder);
    }

    private void SaveOrder()
    {
        if (_isCreating)
        {
            _isCreating = false;
            Order.User = SessionService.CurrentUser;
            _context.Orders.Add(Order);
            _context.SaveChanges();
            NavigationService.GoBack();
            OnChanges?.Invoke();
        }
        else
        {
            var order = _context.Orders.Find(Order.Id);
            if (order == null) return;
            order.OrderDate = Order.OrderDate;
            order.DeliveryDate = Order.DeliveryDate;
            order.OrderPoint = Order.OrderPoint;
            order.OrderStatus = Order.OrderStatus;

            _context.SaveChanges();
            NavigationService.GoBack();
            OnChanges?.Invoke();
        }
    }

    private void DeleteOrder()
    {
        var order = _context.Orders.Find(Order.Id);
        if (order == null)
        {
            NavigationService.GoBack();
            return;
        }
        _context.Orders.Remove(order);
        _context.SaveChanges();
        OnChanges?.Invoke();
        NavigationService.GoBack();
    }
}
