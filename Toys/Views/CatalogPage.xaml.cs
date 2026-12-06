using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Toys.Converters;
using Toys.Models;
using Toys.Services;

namespace Toys.Views
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page, INotifyPropertyChanged
    {
        int a = 0;
        public Supplier SelectedSupplier { get; set; } = null!;
        public string SortOrder { get; set; } = "";
        public string SearchText { get; set; } = "";
        private List<Product> _products = [];
        public List<Product> Products { get; set; } = new();
        private readonly ToysContext _context = App.Context;
        public CatalogPage()
        {
            InitializeComponent();

            Init();

            Filter();

            a = 1;
        }

        private void Init()
        {
            _products = _context.Products.Include(p => p.Category).Include(p => p.Manufacturer).Include(p => p.Supplier).ToList();
            if (RoleService.CanSearch & a == 0){            
                MenuSp.Visibility = Visibility.Visible;
                var suppliers = new List<Supplier> { new Supplier { Name = "Все поставщики" } };
                SelectedSupplier = suppliers[0];
                suppliers = suppliers.Concat(_context.Suppliers).ToList();

                var cb = new ComboBox { ItemsSource = suppliers, DisplayMemberPath = nameof(Supplier.Name) };
                cb.SelectionChanged += (s, e) =>
                {
                    if (e.AddedItems[0] is Supplier c) {
                        SelectedSupplier = c;
                        Filter();
                    }
                };
                cb.ItemsSource = suppliers;
                cb.SelectedIndex = 0;
                cb.Margin = new Thickness(3);

                var cbOrder = new ComboBox { ItemsSource = new string[] { "По цене возр.", "По цене убыв.", "По скидке возр.", "По скидке убыв." } };
                cbOrder.SelectionChanged += (s, e) =>                    
                {                                                        
                    if (e.AddedItems[0] is string c)                   
                    {
                        SortOrder = c;
                        Filter();
                    }
                };
                cbOrder.SelectedIndex = 0;
                cbOrder.Margin = new Thickness(3);

                var addProductButton = UIBuilder.GetBtn("Добавить товар", (s, e) =>
                    {
                        NavigationService.Navigate(new ProductEditPage(null, Init));
                    }
                );

                MenuSp.Children.Add(cb);
                MenuSp.Children.Add(cbOrder);
                MenuSp.Children.Add(addProductButton);
            }

            if (RoleService.IsAdmin && a == 0) {
                var ob = UIBuilder.GetBtn("Заказы", (ы, у) => {
                    NavigationService.Navigate(new OrdersPage());
                });
                MenuSp.Children.Add(ob);
            }
        }

        private void Filter()
        {
            var q = _products.AsQueryable();
            if (RoleService.CanSearch) {
                if (!string.IsNullOrWhiteSpace(SearchText)) q = q.Where(p =>
                    p.Name.Contains(SearchText, StringComparison.InvariantCultureIgnoreCase) ||
                    p.Category.Name.Contains(SearchText, StringComparison.InvariantCultureIgnoreCase) ||
                    p.Manufacturer.Name.Contains(SearchText, StringComparison.InvariantCultureIgnoreCase) ||
                    p.Supplier.Name.Contains(SearchText, StringComparison.InvariantCultureIgnoreCase) ||
                    p.Description.Contains(SearchText, StringComparison.InvariantCultureIgnoreCase) ||
                    p.Article == SearchText);

                if (SelectedSupplier.Name != "Все поставщики") q = q.Where(p => p.Supplier == SelectedSupplier);

                q = SortOrder switch
                {
                    "По цене возр." => q.OrderBy(q => q.Price),
                    "По цене убыв." => q.OrderByDescending(q => q.Price),
                    "По скидке возр." => q.OrderBy(q => q.Discount),
                    "По скидке убыв." => q.OrderByDescending(q => q.Discount),
                    _ => q
                };
            }
            Products = q.ToList();
            CatalogListView.ItemsSource = Products;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox tb) {
                SearchText = tb.Text;
                Filter();
            }
        }

        private void CatalogListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!RoleService.IsAdmin) return;
            if (e.AddedItems.Count > 0 && e.AddedItems[0] is Product product) {
                NavigationService.Navigate(new ProductEditPage(product, Init));
            }

            CatalogListView.SelectedItem = null;
        }
    }
}
