using Bicycles.Models;
using Bicycles.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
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

        public bool IsAdmin => SessionService.CurrentUser?.RoleId == 1 && SessionService.CurrentUser != null;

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
        public ICommand UploadPhotoCommand { get; }

        private Action _onChanges;
        private Action<Product> _onCreate = p => { };
        public ProductDetailsViewModel(int? productId, Action<Product> onCreate, Action? onChanges = null)
        {
            _db = AppConfig.DbContext;
            _productId = productId;

            ToggleEditCommand = new RelayCommand(() => IsEditing = true, () => IsAdmin && !IsEditing);
            SaveCommand = new RelayCommand(async () => await SaveChangesAsync(), () => IsEditing);
            CancelEditCommand = new RelayCommand(CancelEdit, () => IsEditing);
            GoBackCommand = new RelayCommand(() => NavigationService.GoBack());
            DeleteCommand = new RelayCommand(DeleteProduct, () => !_isCreating);
            UploadPhotoCommand = new RelayCommand(UploadPhoto, () => IsEditing);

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

        private void UploadPhoto() {

            var dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.jpg;*.png;*.webp;*.jpeg";

            if (dlg.ShowDialog() != true) return;
            string filename = dlg.FileName;

            using var stream = new FileStream(filename, FileMode.Open, FileAccess.Read);
            string extension = Path.GetExtension(filename);
            if (!File.Exists(filename) || !ExtensionAllowed(extension, ".png", ".jpg", ".jpeg", ".webp")) {
                MessageBox.Show($"Расширение {extension} не поддерживается", "Недопустимое расширение", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            stream.Close();

            string newFilename = Guid.NewGuid().ToString() + extension;
            File.Copy(filename, AppDomain.CurrentDomain.BaseDirectory + newFilename);

            if (_product.Photo?.Contains("C:") == true) {
                string oldFilePath = _product.Photo;
                if (!File.Exists(oldFilePath)) MessageBox.Show($"{oldFilePath} не найден");
                else File.Delete(oldFilePath);
            }
            
            _product.Photo = newFilename;
            _db.SaveChanges();

            MessageBox.Show("Фото изменено!");

            LoadData();
            _onChanges();
            OnPropertyChanged(nameof(Product));
        }

        private bool ExtensionAllowed(string extension, params string[] extensions) => extensions.Contains(extension.ToLower());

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
