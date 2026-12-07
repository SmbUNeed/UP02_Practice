using Materials.Pages;
using Materials.Services;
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

namespace Materials
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigated += Navigated;
            Session.UserChanged += u => LoginBtn.Content = u?.Fullname ?? "Гость";
            MainFrame.Navigate(new AuthPage());

            NavBtn.Click += (_, _) => MainFrame.GoBack();
            LoginBtn.Click += (_, _) => MainFrame.Navigate(new AuthPage());
        }

        private void Navigated(object sender, NavigationEventArgs e) {
            if (e.Content is Page p) {
                Title = p.Title;
                LoginBtn.Visibility = p is AuthPage ? Visibility.Hidden : Visibility.Visible;
                NavBtn.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Hidden;
            }
        }
    }
}