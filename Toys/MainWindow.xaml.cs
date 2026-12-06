using System.ComponentModel;
using System.Runtime.CompilerServices;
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
using Toys.Models;
using Toys.Services;
using Toys.Views;

namespace Toys
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigated += Navigated;
            LoginBtn.Content = "Вход";
            GoBackBtn.Content = "<-- Назад";
            GoBackBtn.Click += (s, e) => MainFrame.GoBack();

            SessionService.OnUserChanged += UserChanged;
        }

        private void Navigated(object sender, NavigationEventArgs e) {
            if (e.Content is Page pg) {
                Title = pg.Title;
                OnPropertyChanged(nameof(Title));
            }
            if (e.Content is AuthPage)
            {
                LoginBtn.Visibility = Visibility.Hidden;
            }
            else LoginBtn.Visibility = Visibility.Visible;


            GoBackBtn.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Hidden;
        }

        private void UserChanged(User? user) {
            LoginBtn.Content = user?.RoleId switch
            {
                null => "Вход",
                _ => user.Fullname
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}