using System.Configuration;
using System.Windows;
using UniversityAdminApp.Services;
using UniversityAdminApp.ViewModels;

namespace UniversityAdminApp.Views
{
    public partial class LoginWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();

            try
            {
                string apiUrl;
                try
                {
                    apiUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
                    if (string.IsNullOrEmpty(apiUrl))
                    {
                        apiUrl = "https://localhost:7250";
                    }
                }
                catch
                {
                    apiUrl = "https://localhost:7250";
                }

                _apiService = new ApiService(apiUrl);
                _viewModel = new LoginViewModel(_apiService);

                DataContext = _viewModel;

                txtLogin.Text = "admin";
                txtPassword.Password = "admin123";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                _viewModel.Login = txtLogin.Text.Trim();
                _viewModel.Password = txtPassword.Password;

                if (string.IsNullOrWhiteSpace(_viewModel.Login) ||
                    string.IsNullOrWhiteSpace(_viewModel.Password))
                {
                    MessageBox.Show("Введите логин и пароль", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                LoginButton.IsEnabled = false;
                LoginButton.Content = "Подключение...";

                var success = await _viewModel.LoginAsync();

                if (success)
                {
                    MessageBox.Show("Авторизация успешна!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    var mainWindow = new MainWindow(_apiService);
                    mainWindow.Show();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);

                    txtPassword.Password = "";
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}\n\nПроверьте:\n1. Запущен ли API сервер\n2. Правильный ли URL API\n3. Сетевое подключение",
                    "Ошибка соединения",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {

                LoginButton.IsEnabled = true;
                LoginButton.Content = "Войти";
            }
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {

            if (e.Key == System.Windows.Input.Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        private void TxtLogin_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void TxtPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }
    }
}