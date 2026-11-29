using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Bicycles.Models;
using Bicycles.Services;
using Bicycles.Views;

namespace Bicycles.ViewModels;

public class AuthViewModel : IViewModel, INotifyPropertyChanged
{
    private readonly ICoreDbContext _context = AppConfig.DbContext;
    private string? _errorText = null;
    public string? ErrorText { get => _errorText; set {
            _errorText = value;
            OnPropertyChanged(nameof(ErrorText));
        } }
    public string Fullname { get; set; } = "";
    public string LoginText { get; set; } = "";
    public string Password { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";

    private bool _isRegister = false;
    public bool IsRegister
    {
        get => _isRegister;
        set
        {
            if (_isRegister == value) return;
            _isRegister = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CurrentActionText));
            OnPropertyChanged(nameof(RegisterVisibility));
            OnPropertyChanged(nameof(SubmitActionText));
            OnPropertyChanged(nameof(OtherActionText));
        }
    }

    public string CurrentActionText { get => IsRegister ? "Регистрация" : "Вход"; }
    public Visibility RegisterVisibility { get => IsRegister ? Visibility.Visible : Visibility.Hidden; }
    public string SubmitActionText { get => IsRegister ? "Зарегистрироваться" : "Войти"; }
    public string OtherActionText { get => IsRegister ? "Вход" : "Регистрация"; }

    public ICommand OtherActionCommand { get; }
    public ICommand SubmitCommand { get; }
    public ICommand GoCatalogCommand { get; }
    public AuthViewModel(bool isRegister) {
        _context = AppConfig.DbContext;
        IsRegister = isRegister;

        OtherActionCommand = new RelayCommand(() => IsRegister = !IsRegister);
        SubmitCommand = new RelayCommand(Submit);
        GoCatalogCommand = new RelayCommand(() => NavigationService.Navigate(new CatalogView()));
    }

    public void Login() {
        var user = _context.Users.First();
        /*Console.WriteLine("Попытка входа");
        if (string.IsNullOrEmpty(LoginText)) {
            ErrorText = "Введите логин!";
            return;
        }
        if (string.IsNullOrEmpty(Password))
        {
            ErrorText = "Введите пароль!";
            return;
        }
        var user = _context.Users.FirstOrDefault(u => u.Login == LoginText);
        if (user == null || user.Password != Password) {
            ErrorText = "Неверный логин или пароль";
            return;
        }
        ErrorText = null;*/
        SessionService.CurrentUser = user;
        NavigationService.Navigate(new CatalogView());
        Console.WriteLine("Вход выполнен");
    }

    private void Submit()
    {
        if (IsRegister) Register(); else Login();
    }

    public void Register() {
        if (!RegisterFieldsCorrect()) return;
        var user = new User
        {
            Fullname = Fullname,
            Login = LoginText,
            Password = Password,
            RoleId = 3
        };
        _context.Users.Add(user);
        _context.SaveChanges();
        IsRegister = false;
    }

    private bool RegisterFieldsCorrect() {
        if (string.IsNullOrEmpty(Fullname))
        {
            ErrorText = "Введите ваше имя!";
            return false;
        }
        if (string.IsNullOrEmpty(LoginText))
        {
            ErrorText = "Введите логин!";
            return false;
        }
        if (string.IsNullOrEmpty(Password))
        {
            ErrorText = "Введите пароль!";
            return false;
        }
        if (string.IsNullOrEmpty(ConfirmPassword))
        {
            ErrorText = "Введите повторный пароль!";
            return false;
        }
        if (ConfirmPassword != Password)
        {
            ErrorText = "Пароли не совпадают!";
            return false;
        }
        if (_context.Users.Any(u => u.Login == LoginText))
        {
            ErrorText = "Логин занят";
            return false;
        }
        return true;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
