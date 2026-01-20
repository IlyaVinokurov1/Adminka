using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using System.Linq;
using System.Windows;

namespace UniversityAdminApp.Views.CRUD
{
    public partial class EditSubjectWindow : Window
    {
        private readonly ApiService _apiService;
        private readonly Subject _subject;

        public EditSubjectWindow(ApiService apiService, Subject subject)
        {
            InitializeComponent();
            _apiService = apiService;
            _subject = subject;
            LoadData();
            LoadTeachersAndGroups();
        }

        private void LoadData()
        {
            txtTitle.Text = $"Редактирование: {_subject.Name}";
            txtName.Text = _subject.Name;
            txtCode.Text = _subject.Code;
            txtDescription.Text = _subject.Description ?? "";
        }

        private async void LoadTeachersAndGroups()
        {
            try
            {
                var teachers = await _apiService.GetTeachersAsync();
                if (teachers != null)
                {
                    cmbTeacher.ItemsSource = teachers;

                    if (_subject.TeacherId.HasValue)
                    {
                        var currentTeacher = teachers.FirstOrDefault(t => t.Id == _subject.TeacherId.Value);
                        if (currentTeacher != null)
                        {
                            cmbTeacher.SelectedItem = currentTeacher;
                        }
                    }
                }

                var groups = await _apiService.GetGroupsAsync();
                if (groups != null)
                {
                    var groupItems = groups.ToList();
                    groupItems.Insert(0, new Group { Id = 0, Name = "Не назначена" });
                    cmbGroup.ItemsSource = groupItems;

                    if (_subject.GroupId.HasValue)
                    {
                        var currentGroup = groups.FirstOrDefault(g => g.Id == _subject.GroupId.Value);
                        if (currentGroup != null)
                        {
                            cmbGroup.SelectedItem = currentGroup;
                        }
                    }
                    else
                    {
                        cmbGroup.SelectedItem = groupItems.First(g => g.Id == 0);
                    }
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

                var updateDto = new UpdateSubjectDto
                {
                    Name = txtName.Text.Trim(),
                    Code = txtCode.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    TeacherId = ((UserShort)cmbTeacher.SelectedItem).Id,
                    GroupId = cmbGroup.SelectedItem is Group group && group.Id > 0
                             ? group.Id
                             : (int?)null
                };

                var success = await _apiService.UpdateSubjectAsync(_subject.Id, updateDto);

                if (success)
                {
                    MessageBox.Show("Предмет обновлен!");
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка обновления предмета");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}