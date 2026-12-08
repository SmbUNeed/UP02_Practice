using Materials.Services;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для AuthPaage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";

        public AuthPage()
        {
            InitializeComponent();

            DataContext = this;

            Init();
        }

        private void Init(){
            var tb = new TextBlock { Text = "Авторизация", FontSize = 20, HorizontalAlignment = HorizontalAlignment.Center };
            MainSp.Children.Add(tb);
            MainSp.Children.Add(InputPair("Логин", nameof(Login)));
            MainSp.Children.Add(InputPair("Пароль", nameof(Password)));
            MainSp.Children.Add(CreateButton("Войти", (s, e) => LoginF()));
            MainSp.Children.Add(CreateButton("Каталог", (s, e) => NavigationService.Navigate(new CatalogPage())));
        }

        private void LoginF(){
            var user = App.Context.Users.FirstOrDefault(u => u.Login == Login && u.Password == Password);
            if (ErrorIf(user == null, "Неверный логин или пароль")) return;
            Session.CurrentUser = user;
            NavigationService.Navigate(new CatalogPage());
        }
    }
}
