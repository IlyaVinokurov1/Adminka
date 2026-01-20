using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using System.Linq;
using System.Windows;

namespace UniversityAdminApp.Views.CRUD
{
    public partial class AddGroupWindow : Window
    {
        private readonly ApiService _apiService;
        public Group? NewGroup { get; private set; }

        public AddGroupWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadTeachers();
        }

        private async void LoadTeachers()
        {
            try
            {
                var teachers = await _apiService.GetTeachersAsync();
                if (teachers != null)
                {

                    var teacherList = teachers.ToList();
                    teacherList.Insert(0, new UserShort { Id = 0, FullName = "Не назначен" });


                    cmbTeacher.ItemsSource = teacherList;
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

                NewGroup = await _apiService.CreateGroupAsync(groupDto);

                if (NewGroup != null)
                {
                    MessageBox.Show("Группа создана!");
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка создания группы");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}