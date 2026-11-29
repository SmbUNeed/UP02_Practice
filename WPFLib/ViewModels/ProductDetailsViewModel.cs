using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Bicycles.Models;
using Bicycles.Services;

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

        public bool IsAdmin => SessionService.CurrentUser?.RoleId != 3;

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

        public ProductDetailsViewModel(int? productId)
        {
            _db = AppConfig.DbContext;
            _productId = productId;

            ToggleEditCommand = new RelayCommand<object>(_ => IsEditing = true, _ => IsAdmin && !IsEditing);
            SaveCommand = new RelayCommand<object>(async _ => await SaveChangesAsync(), _ => IsEditing);
            CancelEditCommand = new RelayCommand<object>(_ => CancelEdit(), _ => IsEditing);
            GoBackCommand = new RelayCommand<object>(_ => NavigationService.GoBack());

            LoadData();
        }

        private void LoadData()
        {
            Product = _db.Products
                .First(p => p.Id == _productId);
        }

        private async Task SaveChangesAsync()
        {
            try
            {
                await _db.SaveChangesAsync();
                IsEditing = false;
                MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelEdit()
        {
            LoadData();
            IsEditing = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
