using Bicycles.Models;
using Bicycles.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Bicycles.ViewModels
{
    public class ProductDetailsViewModel : INotifyPropertyChanged
    {
        private readonly ICoreDbContext _db;
        private readonly int? _productId;

        private Product _product = null!;
        public Product Product
        {
            get => _product;
            set { _product = value; OnPropertyChanged(); }
        }
        public ObservableCollection<Category> CategoriesList { get; } = new();
        public ObservableCollection<Manufacturer> ManufacturersList { get; } = new();
        public ObservableCollection<Supplier> SuppliersList { get; } = new();

        public bool IsAdmin => SessionService.CurrentUser?.RoleId != 3;

        private bool _isCreating;
        private bool _isEditing;
        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                _isEditing = value;
                OnPropertyChanged();
                (ToggleEditCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
                (SaveCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
                (CancelEditCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
            }
        }

        private string _newReviewText = string.Empty;
        public string NewReviewText { get => _newReviewText; set { _newReviewText = value; OnPropertyChanged(); } }

        private int _newReviewRating = 5;
        public int NewReviewRating { get => _newReviewRating; set { _newReviewRating = value; OnPropertyChanged(); } }

        public ICommand ToggleEditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand DeleteCommand { get; }

        private Action _onChanges;
        private Action<Product> _onCreate = p => { };
        public ProductDetailsViewModel(int? productId, Action<Product> onCreate, Action? onChanges = null)
        {
            _db = AppConfig.DbContext;
            _productId = productId;

            ToggleEditCommand = new RelayCommand<object>(_ => IsEditing = true, _ => IsAdmin && !IsEditing);
            SaveCommand = new RelayCommand<object>(async _ => await SaveChangesAsync(), _ => IsEditing);
            CancelEditCommand = new RelayCommand<object>(_ => CancelEdit(), _ => IsEditing);
            GoBackCommand = new RelayCommand<object>(_ => NavigationService.GoBack());
            DeleteCommand = new RelayCommand<object>(o => DeleteProduct(), o => !_isCreating);

            _onCreate = onCreate;
            if (onChanges == null) onChanges = () => { };
            _onChanges = onChanges;

            LoadData();
        }

        private void LoadData()
        {
            LoadReferenceData();
            if (_productId == null)
            {
                IsEditing = true;
                _isCreating = true;
                Product = new Product();
                return;
            }
            else
            {
                Product = _db.Products.Include(p => p.Category)
                    .Include(p => p.Manufacturer)
                    .Include(p => p.Supplier)
                    .First(p => p.Id == _productId);
                _isCreating = false;
            }
        }

        private void LoadReferenceData()
        {
            CategoriesList.Clear();
            foreach (var cat in _db.Categories.OrderBy(c => c.Name))
                CategoriesList.Add(cat);

            ManufacturersList.Clear();
            foreach (var mfr in _db.Manufacturers.OrderBy(m => m.Name))
                ManufacturersList.Add(mfr);

            SuppliersList.Clear();
            foreach (var sup in _db.Suppliers.OrderBy(s => s.Name))
                SuppliersList.Add(sup);
        }

        private async Task SaveChangesAsync()
        {
            try
            {
                if (_isCreating)
                {
                    _db.Products.Add(_product);
                    await _db.SaveChangesAsync();
                    _isCreating = false;
                    _onCreate(_product);
                }
                else await _db.SaveChangesAsync();
                
                IsEditing = false;
                _onChanges();
                MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.InnerException?.Message ?? ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteProduct()
        {
            if (Product == null || !_db.Products.Any(p => p == Product))
            {
                MessageBox.Show("Товара не существует!");
                return;
            }
            if (MessageBox.Show("Вы уверены что хотите удалить данный товар?", "Удаление товара", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _db.Products.Remove(_product);
                _db.SaveChanges();
                GoBackCommand.Execute(null);
                _onChanges();
            }
        }

        private void CancelEdit()
        {
            LoadData();
            IsEditing = false;
            if (_isCreating)
            {
                NavigationService.GoBack();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
