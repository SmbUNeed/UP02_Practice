using Materials.Models;
using Materials.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        Dictionary<string, Func<IQueryable<Product>, IQueryable<Product>>> _sortList = new Dictionary<string, Func<IQueryable<Product>, IQueryable<Product>>>()
        {
            { "В наличии ↑", q => q.OrderBy(p => p.Stock) },
            { "В наличии ↓", q => q.OrderByDescending(p => p.Stock) },
            { "Цена ↑", q => q.OrderBy(p => p.Price) },
            { "Цена ↓", q => q.OrderByDescending(p => p.Price) },
            { "Скидка ↑", q => q.OrderBy(p => p.Discount) },
            { "Скидка ↓", q => q.OrderByDescending(p => p.Discount) },
        };
        private string _s = "В наличии ↑";
        public string SortOrder { get => _s; set { _s = value; Filter(); } }
        public Manufacturer _selectedManufacturer = new Manufacturer { Id = 0, Name = "Все производители" };

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; Filter(); }
        }
        private List<Product> _products = new();
        public List<Product> Products { get => _products; }
        public CatalogPage()
        {
            InitializeComponent();

            DataContext = this;

            LoadData();

            Init();
        }

        private void LoadData() {
            _products = App.Context.Products
                .Include(p => p.Manufacturer)
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .ToList();
            ProductList.ItemsSource = Products;
        }

        private void Filter()
        {
            IEnumerable<Product> q = Products;

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                q = q.Where(p =>
                    (p.Name?.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                    (p.Category?.Name?.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                    (p.Supplier?.Name?.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                    (p.Description?.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase) ?? false));
            }

            if (_selectedManufacturer is not null && _selectedManufacturer.Name != "Все производители")
            {
                q = q.Where(p => p.Manufacturer?.Id == _selectedManufacturer.Id);
            }

            var ordered = _sortList[SortOrder](q.AsQueryable());
            ProductList.ItemsSource = ordered.ToList();
        }

        private void Init() {
            if (Session.CanFilter) {
                var tbxS = new TextBox();
                tbxS.SetBinding(TextBox.TextProperty, new Binding(nameof(SearchText)) { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged, Mode = BindingMode.TwoWay });
                tbxS.Width = 100;

                var sortCb = GetComboBox(_sortList.Keys.ToList(), "", s => { SortOrder = s; Filter(); }, "В наличии ↑");
                sortCb.Width = 50;

                var manufacturers = new List<Manufacturer> { new Manufacturer { Id = 0, Name = "Все производители" } }
                .Concat(App.Context.Manufacturers.AsNoTracking())
                .ToList();

                var mcb = GetComboBox(manufacturers, nameof(Manufacturer.Name), m =>
                {
                    _selectedManufacturer = m;
                    Filter();
                }, _selectedManufacturer);
                mcb.Width = 50;


                MenuSp.Children.Add(TB("Поиск"));
                MenuSp.Children.Add(tbxS);
                MenuSp.Children.Add(TB("Сортировка"));
                MenuSp.Children.Add(sortCb);
                MenuSp.Children.Add(TB("Производитель"));
                MenuSp.Children.Add(mcb);
                Filter();

                ProductList.SelectionChanged += (s, e) =>
                {
                    if (!Session.CanFilter) return;
                    if (e.AddedItems.Count > 0 && e.AddedItems[0] is Product p) {
                        NavigationService.Navigate(new ProductEditPage(p, () => { LoadData(); Filter(); }));
                    }
                };
            }
            if (Session.IsAdmin) {
                MenuSp.Children.Add(CreateButton("Добавить товар", (s, e) =>
                {
                    NavigationService.Navigate(new ProductEditPage(null, () => { LoadData(); Filter(); }));
                }));
                MenuSp.Children.Add(CreateButton("Заказы", (s, e) =>
                {
                    NavigationService.Navigate(new OrdersPage());
                }));
            }
        }
    }
}
