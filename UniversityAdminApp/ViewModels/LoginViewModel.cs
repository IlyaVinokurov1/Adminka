using UniversityAdminApp.Services;
using System.Windows;

namespace UniversityAdminApp.ViewModels
{
    public class LoginViewModel
    {
        private readonly ApiService _apiService;
        private string _login = "";
        private string _password = "";

        public string Login
        {
            get => _login;
            set => _login = value;
        }

        public string Password
        {
            get => _password;
            set => _password = value;
        }

        public LoginViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<bool> LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Введите логин и пароль");
                return false;
            }

            try
            {
                var success = await _apiService.LoginAsync(Login, Password);
                return success;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
                return false;
            }
        }
    }
}