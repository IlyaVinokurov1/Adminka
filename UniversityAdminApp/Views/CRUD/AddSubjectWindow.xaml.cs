using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using System.Linq;
using System.Windows;

namespace UniversityAdminApp.Views.CRUD
{
    public partial class AddSubjectWindow : Window
    {
        private readonly ApiService _apiService;
        public Subject? NewSubject { get; private set; }

        public AddSubjectWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var teachers = await _apiService.GetTeachersAsync();
                if (teachers != null)
                {
                    cmbTeacher.ItemsSource = teachers;
                }

                var groups = await _apiService.GetGroupsAsync();
                if (groups != null)
                {
                    var groupList = groups.ToList();
                    groupList.Insert(0, new Group { Id = 0, Name = "Не назначена" });

                    cmbGroup.ItemsSource = groupList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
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
                    string.IsNullOrWhiteSpace(txtCode.Text) ||
                    cmbTeacher.SelectedItem == null)
                {
                    MessageBox.Show("Заполните обязательные поля");
                    return;
                }

                var subjectDto = new CreateSubjectDto
                {
                    Name = txtName.Text.Trim(),
                    Code = txtCode.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    TeacherId = ((UserShort)cmbTeacher.SelectedItem).Id,
                    GroupId = cmbGroup.SelectedItem is Group group && group.Id > 0
                             ? group.Id
                             : (int?)null
                };

                NewSubject = await _apiService.CreateSubjectAsync(subjectDto);

                if (NewSubject != null)
                {
                    MessageBox.Show("Предмет создан!");
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка создания предмета");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}