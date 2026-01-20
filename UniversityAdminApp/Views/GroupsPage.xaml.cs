using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using UniversityAdminApp.Views.CRUD;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace UniversityAdminApp.Views
{
    public partial class GroupsPage : Page
    {
        private readonly ApiService _apiService;
        private ObservableCollection<Group> _groups = new();

        public GroupsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            GroupsGrid.ItemsSource = _groups;
            LoadGroups();
        }

        private async void LoadGroups()
        {
            try
            {
                var groups = await _apiService.GetGroupsAsync();
                if (groups != null)
                {
                    _groups.Clear();
                    foreach (var group in groups)
                    {
                        _groups.Add(group);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп: {ex.Message}");
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadGroups();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddGroupWindow(_apiService);
            addWindow.Owner = Window.GetWindow(this);

            if (addWindow.ShowDialog() == true)
            {
                LoadGroups();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsGrid.SelectedItem is Group selectedGroup)
            {
                var editWindow = new EditGroupWindow(_apiService, selectedGroup);
                editWindow.Owner = Window.GetWindow(this);

                if (editWindow.ShowDialog() == true)
                {
                    LoadGroups();
                }
            }
            else
            {
                MessageBox.Show("Выберите группу для редактирования");
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsGrid.SelectedItem is Group selectedGroup)
            {
                var result = MessageBox.Show(
                    $"Удалить группу {selectedGroup.Name}?\nВНИМАНИЕ: Будут удалены все связанные студенты!",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var success = await _apiService.DeleteGroupAsync(selectedGroup.Id);
                        if (success)
                        {
                            MessageBox.Show("Группа удалена");
                            LoadGroups();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при удалении группы");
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
                MessageBox.Show("Выберите группу для удаления");
            }
        }

        private async void BtnViewStudents_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsGrid.SelectedItem is Group selectedGroup)
            {
                try
                {
                    var students = await _apiService.GetUsersByGroupAsync(selectedGroup.Id);
                    if (students != null && students.Count > 0)
                    {
                        string studentList = string.Join("\n", students.Select(s => s.FullName));
                        MessageBox.Show($"Студенты группы {selectedGroup.Name}:\n\n{studentList}",
                            $"Студенты ({students.Count} чел.)");
                    }
                    else
                    {
                        MessageBox.Show("В группе нет студентов");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Выберите группу");
            }
        }
    }
}