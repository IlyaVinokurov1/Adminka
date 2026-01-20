using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using UniversityAdminApp.Common;
using UniversityAdminApp.Models;
using UniversityAdminApp.Services;

namespace UniversityAdminApp.ViewModels
{
    public class UsersViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private ObservableCollection<User> _users = new();
        private User? _selectedUser;

        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetField(ref _users, value);
        }

        public User? SelectedUser
        {
            get => _selectedUser;
            set => SetField(ref _selectedUser, value);
        }

        public RelayCommand LoadUsersCommand { get; }
        public RelayCommand AddUserCommand { get; }
        public RelayCommand EditUserCommand { get; }
        public RelayCommand DeleteUserCommand { get; }

        public UsersViewModel(ApiService apiService)
        {
            _apiService = apiService;

            LoadUsersCommand = new RelayCommand(async _ => await LoadUsersAsync());
            AddUserCommand = new RelayCommand(_ => AddUser());
            EditUserCommand = new RelayCommand(_ => EditUser());
            DeleteUserCommand = new RelayCommand(async _ => await DeleteUserAsync());

            LoadUsersCommand.Execute(null);
        }

        private async Task LoadUsersAsync()
        {
            var users = await _apiService.GetUsersAsync();
            if (users != null)
            {
                Users = new ObservableCollection<User>(users);
            }
        }

        private void AddUser()
        {
            MessageBox.Show("Добавление пользователя - функция в разработке");
        }

        private void EditUser()
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования");
                return;
            }
            MessageBox.Show($"Редактирование пользователя {SelectedUser.FullName} - функция в разработке");
        }

        private async Task DeleteUserAsync()
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для удаления");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить пользователя {SelectedUser.FullName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _apiService.DeleteUserAsync(SelectedUser.Id);
                if (success)
                {
                    MessageBox.Show("Пользователь удален");
                    await LoadUsersAsync();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении пользователя");
                }
            }
        }
    }
}