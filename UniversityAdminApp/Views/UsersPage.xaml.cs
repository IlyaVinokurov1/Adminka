using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using UniversityAdminApp.Views.CRUD;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace UniversityAdminApp.Views
{
    public partial class UsersPage : Page
    {
        private readonly ApiService _apiService;
        private ObservableCollection<User> _users = new();

        public UsersPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            UsersGrid.ItemsSource = _users;
            LoadUsers();
        }

        private async void LoadUsers()
        {
            try
            {
                var users = await _apiService.GetUsersAsync();
                if (users != null)
                {
                    _users.Clear();
                    foreach (var user in users)
                    {
                        _users.Add(user);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddUserWindow(_apiService);
            addWindow.Owner = Window.GetWindow(this);

            if (addWindow.ShowDialog() == true)
            {
                LoadUsers(); 
            }
        }

        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem is User selectedUser)
            {
                var editWindow = new EditUserWindow(_apiService, selectedUser);
                editWindow.Owner = Window.GetWindow(this);

                if (editWindow.ShowDialog() == true)
                {
                    LoadUsers(); 
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования");
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem is User selectedUser)
            {
                var result = MessageBox.Show(
                    $"Удалить пользователя {selectedUser.FullName}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var success = await _apiService.DeleteUserAsync(selectedUser.Id);
                        if (success)
                        {
                            MessageBox.Show("Пользователь удален");
                            LoadUsers();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при удалении пользователя");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления");
            }
        }
    }
}