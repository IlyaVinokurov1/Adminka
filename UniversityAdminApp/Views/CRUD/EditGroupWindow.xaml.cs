using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using System.Linq;
using System.Windows;

namespace UniversityAdminApp.Views.CRUD
{
    public partial class EditGroupWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly Group _group;

        public EditGroupWindow(ApiService apiService, Group group)
        {
            InitializeComponent();
            _apiService = apiService;
            _group = group;
            LoadData();
            LoadTeachers();
        }

        private void LoadData()
        {
            txtTitle.Text = $"Редактирование: {_group.Name}";
            txtName.Text = _group.Name;
            txtCode.Text = _group.Code;
        }

        private async void LoadTeachers()
        {
            try
            {
                var teachers = await _apiService.GetTeachersAsync();
                if (teachers != null)
                {
                    cmbTeacher.ItemsSource = teachers;
                    cmbTeacher.Items.Add(new UserShort { Id = 0, FullName = "Не назначен" });

                    if (_group.TeacherId.HasValue)
                    {
                        var currentTeacher = teachers.FirstOrDefault(t => t.Id == _group.TeacherId.Value);
                        if (currentTeacher != null)
                        {
                            cmbTeacher.SelectedItem = currentTeacher;
                        }
                    }
                    else
                    {
                        cmbTeacher.SelectedItem = cmbTeacher.Items.Cast<UserShort>()
                            .FirstOrDefault(item => item.Id == 0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки преподавателей: {ex.Message}");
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
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtCode.Text))
                {
                    MessageBox.Show("Заполните название и код группы");
                    return;
                }

                var groupDto = new CreateGroupDto
                {
                    Name = txtName.Text.Trim(),
                    Code = txtCode.Text.Trim(),
                    TeacherId = cmbTeacher.SelectedItem is UserShort teacher && teacher.Id > 0
                              ? teacher.Id
                              : (int?)null
                };

                var success = await _apiService.UpdateGroupAsync(_group.Id, groupDto);

                if (success)
                {
                    MessageBox.Show("Группа обновлена!");
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка обновления группы");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}