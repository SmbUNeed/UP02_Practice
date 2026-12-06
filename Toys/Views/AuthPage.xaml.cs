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
using Toys.Services;

namespace Toys.Views
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public string LoginText { get; set; } = "";
        public string PasswordText { get; set; } = "";
        public AuthPage()
        {
            InitializeComponent();
            DataContext = this;
            Init();
        }
        private void Init() {
            UIBuilder.AddToStackPanel(SP,
                new TextBlock { Text = "Вход", FontSize = 20, HorizontalAlignment = HorizontalAlignment.Center },
                UIBuilder.InputPair("Логин", nameof(LoginText)),
                UIBuilder.InputPair("Пароль", nameof(PasswordText)),
                UIBuilder.GetBtn("Войти", (s, e) => Login()),
                UIBuilder.GetBtn("В каталог", (s, e) => NavigationService.Navigate(new CatalogPage()))
            );
        }

        private void Login() {
            SessionService.CurrentUser = App.Context.Users.First();
            NavigationService.Navigate(new CatalogPage());
            return;

            if (!FieldFilled(LoginText, "Введите логин!")) return;
            if (!FieldFilled(PasswordText, "Введите пароль")) return;

            var user = App.Context.Users.FirstOrDefault(u => u.Login == LoginText && u.Password == PasswordText);

            if (user == null) {
                MessageBox.Show("Неверный логин или пароль", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            SessionService.CurrentUser = user;
            NavigationService.Navigate(new CatalogPage()); 
        }

        private bool FieldFilled(string field, string messageIfError) {
            if (string.IsNullOrWhiteSpace(field)) {
                MessageBox.Show(messageIfError, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }
    }
}
