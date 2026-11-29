using Bicycles.Models;
using Bicycles.Services;
using Bicycles.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Bicycles.ViewModels;

public class CatalogViewModel : INotifyPropertyChanged
{
    private readonly ICoreDbContext _db;

    private List<Product> _allProducts = new();
    public ObservableCollection<Product> ProductsToShow { get; } = new();
    public ObservableCollection<CartItemViewModel> CartItems { get; } = new();

    public ObservableCollection<string> CategoriesList { get; } = new();

    public ObservableCollection<string> OrderByList { get; } = new()
    {
        "По названию ↑", "По названию ↓",
        "По цене ↑", "По цене ↓",
        "По остатку ↑", "По остатку ↓",
        "По скидке ↑", "По скидке ↓"
    };

    public ObservableCollection<string> DiscountFilterList { get; } = new()
    {
        "Все диапазоны",
        "0 - 11,99%",
        "12 - 18,99%",
        "19% и более"
    };

    private string _filterItem = "Все";
    public string FilterItem
    {
        get => _filterItem;
        set { if (_filterItem == value) return; _filterItem = value; OnPropertyChanged(); ApplyFilters(); }
    }

    private string _discountFilterItem = "Все диапазоны";
    public string DiscountFilterItem
    {
        get => _discountFilterItem;
        set { if (_discountFilterItem == value) return; _discountFilterItem = value; OnPropertyChanged(); ApplyFilters(); }
    }

    private string _orderByItem = "По названию ↑";
    public string OrderByItem
    {
        get => _orderByItem;
        set { if (_orderByItem == value) return; _orderByItem = value; OnPropertyChanged(); ApplyFilters(); }
    }

    private string _searchStringValue = string.Empty;
    public string SearchStringValue
    {
        get => _searchStringValue;
        set { if (_searchStringValue == value) return; _searchStringValue = value; OnPropertyChanged(); ApplyFilters(); }
    }

    private bool IsAdmin => SessionService.CurrentUser?.RoleId == 1;
    private bool CanManageProducts => IsAdmin;
    private bool CanFilter => SessionService.CurrentUser?.RoleId <= 2;
    public bool CanBuy => SessionService.CurrentUser != null;

    public Visibility CanFilterVisibility => CanFilter ? Visibility.Visible : Visibility.Collapsed;
    public Visibility CanManageVisibility => CanManageProducts ? Visibility.Visible : Visibility.Collapsed;
    public Visibility CanBuyVisibility => CanBuy ? Visibility.Visible : Visibility.Collapsed;

    public ICommand CheckoutCommand { get; }


    public decimal CartTotal
    {
        get => CartItems.Sum(i => i.Total);
    }


    public ICommand AddToCartCommand { get; }
    public ICommand IncreaseQuantityCommand { get; }
    public ICommand DecreaseQuantityCommand { get; }
    public ICommand RemoveFromCartCommand { get; }
    public ICommand OpenProductDetailsCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand EditProductCommand { get; }
    public ICommand OpenOrdersCommand { get; }

    public CatalogViewModel()
    {
        _db = AppConfig.DbContext;

        AddToCartCommand = new RelayCommand<Product>(AddToCart);
        IncreaseQuantityCommand = new RelayCommand<CartItemViewModel>(item =>
        {
            if (item != null) item.Quantity++;
            OnPropertyChanged(nameof(item.Quantity));
        });
        DecreaseQuantityCommand = new RelayCommand<CartItemViewModel>(item =>
        {
            if (item == null) return;
            if (item.Quantity > 1) item.Quantity--;
            else CartItems.Remove(item);
            OnPropertyChanged(nameof(item.Quantity));
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(CartTotal));
        });
        RemoveFromCartCommand = new RelayCommand<CartItemViewModel>(item =>
        {
            if (item != null) CartItems.Remove(item);
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(CartTotal));
        });
        OpenProductDetailsCommand = new RelayCommand<Product>(OpenDetails);

        CheckoutCommand = new RelayCommand<object>(_ => Checkout());

        AddProductCommand = new RelayCommand<object>(_ => OpenProductEditWindow(null));
        EditProductCommand = new RelayCommand<Product>(OpenProductEditWindow);

        OpenOrdersCommand = new RelayCommand(() => NavigationService.Navigate(new ManageOrdersView()), () => CanFilter);

        LoadData();
    }

    private void LoadData()
    {
        Console.WriteLine(AppContext.BaseDirectory);
        _allProducts = _db.Products
            .Select(p => new Product
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                Discount = p.Discount,
                Unit = p.Unit,
                Photo = p.Photo,
                Category = p.Category,
                Manufacturer = p.Manufacturer,
                Supplier = p.Supplier
            }).ToList();


        foreach (var P in _allProducts)
        {
            Console.WriteLine(P.PhotoPath);
        }

        CategoriesList.Clear();
        CategoriesList.Add("Все");
        foreach (var cat in _allProducts.Select(p => p.Category?.Name ?? "Без категории").Distinct().OrderBy(x => x))
            CategoriesList.Add(cat);

        FilterItem = "Все";
        DiscountFilterItem = "Все диапазоны";
        OrderByItem = "По названию ↑";
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        IEnumerable<Product> query = _allProducts;

        if (!string.IsNullOrWhiteSpace(FilterItem) && FilterItem != "Все")
        {
            query = query.Where(p => (p.Category?.Name ?? "Без категории").Equals(FilterItem, StringComparison.OrdinalIgnoreCase));
        }

        if (DiscountFilterItem != "Все диапазоны")
        {
            query = query.Where(p => p.Discount >= 0).Where(p => DiscountFilterItem switch
            {
                "0 - 11,99%" => p.Discount >= 0m && p.Discount <= 11.99m,
                "12 - 18,99%" => p.Discount >= 12m && p.Discount <= 18.99m,
                "19% и более" => p.Discount >= 19m,
                _ => true
            });
        }

        if (!string.IsNullOrWhiteSpace(SearchStringValue))
        {
            var search = SearchStringValue.Trim().ToLower();
            query = query.Where(p =>
                (p.Name != null && p.Name.ToLower().Contains(search)) ||
                (p.Description != null && p.Description.ToLower().Contains(search)) ||
                (p.Manufacturer != null && p.Manufacturer.Name.ToLower().Contains(search)) ||
                (p.Supplier?.Name != null && p.Supplier.Name.ToLower().Contains(search))
            );
        }

        query = OrderByItem switch
        {
            "По названию ↑" => query.OrderBy(p => p.Name),
            "По названию ↓" => query.OrderByDescending(p => p.Name),
            "По цене ↑" => query.OrderBy(p => p.Price),
            "По цене ↓" => query.OrderByDescending(p => p.Price),
            "По остатку ↑" => query.OrderBy(p => p.Stock),
            "По остатку ↓" => query.OrderByDescending(p => p.Stock),
            "По скидке ↑" => query.OrderBy(p => p.Discount),
            "По скидке ↓" => query.OrderByDescending(p => p.Discount),
            _ => query.OrderBy(p => p.Name)
        };

        ProductsToShow.Clear();
        foreach (var p in query)
            ProductsToShow.Add(p);
    }

    private void AddToCart(Product? product)
    {
        if (product == null || product.Stock <= 0) return;

        var existing = CartItems.FirstOrDefault(x => x.ProductId == product.Id);
        if (existing != null)
        {
            if (existing.Quantity < product.Stock)
                existing.Quantity++;
        }
        else
        {
            var newItem = new CartItemViewModel
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = 1,
                MaxStock = product.Stock
            };

            newItem.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(CartItemViewModel.Total))
                    OnPropertyChanged(nameof(CartTotal));
            };

            CartItems.Add(newItem);
            newItem.Quantity = 1;
            OnPropertyChanged(nameof(CartItems));
            OnPropertyChanged(nameof(CartTotal));
        }
    }

    private void OpenDetails(Product? product)
    {
        if (product == null) return;
        NavigationService.Navigate(new ProductDetailsView(product.Id, p => { ProductsToShow.Add(p); }, LoadData));
    }

    private void OpenProductEditWindow(Product? product)
    {
        NavigationService.Navigate(new ProductDetailsView(product?.Id, p => { 
            if (product == null) ProductsToShow.Add(p);
            LoadData();
        }, LoadData));
        LoadData();
    }

    private void Checkout()
    {
        if (!CanBuy) return;

        NavigationService.Navigate(new OrderView(CartItems.ToList()));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public class CartItemViewModel : INotifyPropertyChanged
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int MaxStock { get; set; }

    private int _quantity = 1;
    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value < 1) value = 1;
            if (value > MaxStock) value = MaxStock;
            if (_quantity == value) return;
            _quantity = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Total));
        }
    }

    public decimal Total => Price * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}