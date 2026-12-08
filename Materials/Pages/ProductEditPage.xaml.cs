using Materials.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using static Materials.Services.UIHelper;

namespace Materials.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductEditPage.xaml
    /// </summary>
    public partial class ProductEditPage : Page
    {
        private bool _isCreate = false;
        private Product Product;
        private Action _after;
        public ProductEditPage(Product? p, Action after)
        {
            InitializeComponent();
            if (p == null) _isCreate = true;
            Product = p ?? new Product();

            _after = after;

            DataContext = Product;

            Init();
        }

        private void Init()
        {
            AddToSp(EditSp,
                InputPair("Артикул", nameof(Product.Article)),
                InputPair("Наименование", nameof(Product.Name)),
                InputPair("Единица измерения", nameof(Product.Unit)),
                InputPair("Цена", nameof(Product.Price)),
                GetComboBox(App.Context.Suppliers.ToList(), nameof(Supplier.Name), s => Product.Supplier = s, Product.Supplier),
                GetComboBox(App.Context.Manufacturers.ToList(), nameof(Manufacturer.Name), m => Product.Manufacturer = m, Product.Manufacturer),
                GetComboBox(App.Context.Categories.ToList(), nameof(Category.Name), c => Product.Category = c, Product.Category),
                InputPair("Скидка", nameof(Product.Discount)),
                InputPair("В наличии", nameof(Product.Stock)),
                InputPair("Описание", nameof(Product.Description))
                );

            if (!_isCreate) MenuSp.Children.Add(CreateButton("Удалить", (_, _) => Delete()));

            AddToSp(MenuSp,
                CreateButton("Сохранить", (_, _) => Save()),
                CreateButton("Отмена", (_, _) => NavigationService.GoBack())
            );

            ChangePhotoBtn.Click += (_, _) =>
            {
                var photoPath = UploadPhoto();
                if (photoPath == null) return;
                Product.Photo = photoPath;
                App.Context.SaveChanges();
                MessageBox.Show("Фото обновлено", "Успех");
            };
        }

        private void Save()
        {
            if (_isCreate)
            {
                App.Context.Products.Add(Product);
            }
            try
            {
                App.Context.SaveChanges();
                MessageBox.Show("Изменения сохранены", "Успех");
                _after();
                NavigationService.GoBack();
            } catch (DbException ex) {
                MessageBox.Show("Ошибка базы данных: " + ex.InnerException);
            }
        }

        private void Delete()
        {
            App.Context.Remove(Product);
            App.Context.SaveChanges();
            if (MessageBox.Show("Вы точно хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            _after();
            NavigationService.GoBack();
        }

        private string? UploadPhoto() {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.jpg;*.png;*jpeg";
            if (dlg.ShowDialog() == true) {
                var file = dlg.FileName;
                if (ErrorIf(!File.Exists(file), "Файл не найден")) return null;

                var exts = new string[] { ".png", ".jpg", ".jpeg" };

                string ext = Path.GetExtension(file);

                if (ErrorIf(!exts.Contains(ext), "Недопустимое расширение, допустимые: " + string.Join(',', exts))) return null;

                var bm = new BitmapImage();
                bm.BeginInit();
                bm.UriSource = new Uri(file);
                bm.CacheOption = BitmapCacheOption.OnLoad;
                bm.EndInit();
                bm.Freeze();
                if (ErrorIf(bm.PixelHeight > 200 || bm.PixelWidth > 300, "Файл превышает максимальный размер (300x200)")) return null;

                var destPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", Guid.NewGuid().ToString() + ext);

                Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images"));

                File.Copy(file, destPath);

                return destPath;
            }

            return null;
        }
    }
}
