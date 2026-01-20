using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using System.Linq;
using System.Windows;

namespace UniversityAdminApp.Views.CRUD
{
    public partial class EditUserWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly User _user;

        public bool UserUpdated { get; private set; }

        public EditUserWindow(ApiService apiService, User user)
        {
            InitializeComponent();
            _apiService = apiService;
            _user = user;
            LoadData();
            LoadRolesAndGroups();
        }

        private void LoadData()
        {
            txtLastName.Text = _user.LastName;
            txtFirstName.Text = _user.FirstName;
            txtMiddleName.Text = _user.MiddleName;
            txtLogin.Text = _user.Login;
            txtEmail.Text = _user.Email;

            Title = $"Редактирование: {_user.FullName}";
        }

        private async void LoadRolesAndGroups()
        {
            try
            {
                Console.WriteLine("Loading roles...");

                var roles = await _apiService.GetRolesAsync();
                Console.WriteLine($"Roles count: {roles?.Count}");

                if (roles != null && roles.Count > 0)
                {
                    var roleItems = roles.Select(r => new ComboBoxItem
                    {
                        Id = r.Id,
                        Name = r.Name
                    }).ToList();

                    Console.WriteLine($"Role items created: {roleItems.Count}");

                    cmbRole.ItemsSource = roleItems;
                    cmbRole.DisplayMemberPath = "Name";
                    cmbRole.SelectedValuePath = "Id";

                    if (roleItems.Count > 0)
                    {
                        cmbRole.SelectedIndex = 0;
                        Console.WriteLine($"Selected role: {((ComboBoxItem)cmbRole.SelectedItem)?.Name}");
                    }
                }
                else
                {
                    Console.WriteLine("No roles loaded");
                    MessageBox.Show("Не удалось загрузить роли. Проверьте API.", "Ошибка");
                }

                Console.WriteLine("Loading groups...");
                var groups = await _apiService.GetGroupsAsync();
                Console.WriteLine($"Groups count: {groups?.Count}");

                if (groups != null)
                {
                    var groupItems = groups.Select(g => new ComboBoxItem
                    {
                        Id = g.Id,
                        Name = g.Name
                    }).ToList();

                    groupItems.Insert(0, new ComboBoxItem { Id = 0, Name = "Не назначена" });

                    cmbGroup.ItemsSource = groupItems;
                    cmbGroup.DisplayMemberPath = "Name";
                    cmbGroup.SelectedValuePath = "Id";

                    cmbGroup.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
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
                    cmbRole.SelectedItem == null)
                {
                    MessageBox.Show("Заполните все обязательные поля", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var updateDto = new UpdateUserDto
                {
                    LastName = txtLastName.Text.Trim(),
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    Login = txtLogin.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Password = !string.IsNullOrEmpty(txtPassword.Password) ?
                               txtPassword.Password : null,
                    RoleId = ((ComboBoxItem)cmbRole.SelectedItem).Id,
                    GroupId = cmbGroup.SelectedItem != null ?
                              ((ComboBoxItem)cmbGroup.SelectedItem).Id :
                              null
                };

                if (updateDto.GroupId == 0)
                {
                    updateDto.GroupId = null;
                }

                var success = await _apiService.UpdateUserAsync(_user.Id, updateDto);

                if (success)
                {
                    UserUpdated = true;
                    MessageBox.Show("Пользователь обновлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при обновлении пользователя", "Ошибка",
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