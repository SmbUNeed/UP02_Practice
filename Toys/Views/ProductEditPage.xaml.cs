using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Toys.Models;
using Toys.Services;

namespace Toys.Views;

/// <summary>
/// Логика взаимодействия для ProductInfoPage.xaml
/// </summary>
public partial class ProductEditPage : Page
{
    private bool _isCreate = false;
    private readonly ToysContext _context;
    public Product Product { get; set; }
    private Action _onBack;
    public ProductEditPage(Product? product, Action onBack)
    {
        Title = product?.Name ?? "Новый товар";
        InitializeComponent();
        _context = App.Context;

        if (product == null) {
            _isCreate = true;
            product = new Product();
        }

        Product = product;

        DataContext = Product;

        _onBack = onBack;

        Init();    
    }

    private void Init() {
        InitProperties();

        InitButtons();
    }

    private void InitButtons() {
        var bSave = UIBuilder.GetBtn(_isCreate ? "Добавить" : "Сохранить",
            (s, e) =>
            {
                try
                {
                    if (_isCreate) _context.Add(Product);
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

        if (!_isCreate){
            var bDelete = UIBuilder.GetBtn("Удалить",
                (s, e) =>
                {
                    try
                    {
                        if (_isCreate) return;
                        if (SessionService.WarnBox("Вы точно хотите удалить товар?") != MessageBoxResult.Yes) return;
                        _context.Remove(Product);
                        _context.SaveChanges();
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

    private void InitProperties() {
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Артикул", nameof(Product.Article)));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Название", nameof(Product.Name)));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Единица измерения", nameof(Product.Unit)));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Цена", nameof(Product.Price)));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.Combo("Категория",
            _context.Categories.ToList(),
            nameof(Category.Name),
            () => Product.Category));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.Combo("Производитель",
            _context.Manufacturers.ToList(),
            nameof(Manufacturer.Name),
            () => Product.Manufacturer));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.Combo("Поставщик",
            _context.Suppliers.ToList(),
            nameof(Supplier.Name),
            () => Product.Supplier));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Скидка", nameof(Product.Discount)));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("На складе", nameof(Product.Stock)));
        UIBuilder.AddToStackPanel(EditSp, UIBuilder.InputPair("Описание", nameof(Product.Description), 4));
    }

    private void UploadImage() {
        var dlg = new OpenFileDialog();
        dlg.Filter = "Изображения|*.png;*.jpg;*.jpeg";

        if (dlg.ShowDialog() != true) return;

        var allowed = new string[] { ".jpg", ".png", ".jpeg" };

        var ext = Path.GetExtension(dlg.FileName.ToLower().Trim());

        if (!allowed.Contains(ext)) {
            MessageBox.Show("Недопустимое расширение файла!", "Файл", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        string dirName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        Directory.CreateDirectory(dirName);

        string destFilename = Path.Combine(dirName, Guid.NewGuid().ToString() + ext);
        
        try {
            CompressAndCopyImage(dlg.FileName, destFilename);

            Product.Photo = destFilename;
            _context.SaveChanges();

            MessageBox.Show("Изображение сохранено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Asterisk);
        } catch (Exception ex) {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CompressAndCopyImage(string path, string destPath) {
        BitmapImage source = new BitmapImage(new Uri(path, UriKind.RelativeOrAbsolute));

        using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)) {
            source.CacheOption = BitmapCacheOption.OnLoad;
            source.StreamSource = stream;
        }
        source.Freeze();


        double scaleX = source.Width / 200;
        double scaleY = source.Height / 300;

        ScaleTransform st = new ScaleTransform(scaleX, scaleY);
        TransformedBitmap tb = new TransformedBitmap(source, st);
        ImgBox.Source = tb;

        BitmapEncoder encoder;
        string extension = Path.GetExtension(destPath).ToLower();

        if (extension == ".png") {
            encoder = new PngBitmapEncoder();
        }
        else {
            encoder = new JpegBitmapEncoder();
        }

        encoder.Frames.Add(BitmapFrame.Create(tb));

        using (FileStream outputStream = new FileStream(destPath, FileMode.Create, FileAccess.Write)) {
            encoder.Save(outputStream);
        }
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        UploadImage();
    }
}
