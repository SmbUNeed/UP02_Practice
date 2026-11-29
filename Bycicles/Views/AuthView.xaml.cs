using Bicycles.ViewModels;
using System.Windows.Controls;

namespace Bicycles.Views;

/// <summary>
/// Логика взаимодействия для AuthView.xaml
/// </summary>
public partial class AuthView : UserControl
{
    public AuthView(bool isRegister)
    {
        InitializeComponent();
        DataContext = new AuthViewModel(isRegister);
    }
}
