using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace UniversityAdminApp.Views.CRUD
{
    public partial class AddUserWindow : Window
    {
        private readonly ApiService _apiService;
        public bool UserAdded { get; private set; }
        public User? NewUser { get; private set; }

        public AddUserWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadRolesAndGroups();
        }

        private async void LoadRolesAndGroups()
        {
            try
            {
                var roles = await _apiService.GetRolesAsync();
                if (roles != null)
                {
                    var roleItems = roles.Select(r => new ComboBoxItem
                    {
                        Id = r.Id,
                        Name = r.Name
                    }).ToList();
                    cmbRole.ItemsSource = roleItems;
                }
                var groups = await _apiService.GetGroupsAsync();
                if (groups != null)
                {
      
                    var groupItems = groups.Select(g => new ComboBoxItem
                    {
                        Id = g.Id,
                        Name = g.Name
                    }).ToList();

                    groupItems.Insert(0, new ComboBoxItem { Id = 0, Name = "Не назначена" });

              
                    cmbGroup.ItemsSource = groupItems;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLogin.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Password) ||
                    cmbRole.SelectedItem == null)
                {
                    MessageBox.Show("Заполните все обязательные поля", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var createUserDto = new CreateUserDto
                {
                    LastName = txtLastName.Text.Trim(),
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    Login = txtLogin.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Password = txtPassword.Password,
                    RoleId = ((ComboBoxItem)cmbRole.SelectedItem).Id,
                    GroupId = cmbGroup.SelectedItem != null ?
                              ((ComboBoxItem)cmbGroup.SelectedItem).Id :
                              null
                };

                NewUser = await _apiService.CreateUserAsync(createUserDto);

                if (NewUser != null)
                {
                    UserAdded = true;
                    MessageBox.Show("Пользователь успешно добавлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении пользователя", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}