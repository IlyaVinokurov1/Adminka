using UniversityAdminApp.Models;
using UniversityAdminApp.Services;
using UniversityAdminApp.Views.CRUD;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace UniversityAdminApp.Views
{
    public partial class SubjectsPage : Page
    {
        private readonly ApiService _apiService;
        private ObservableCollection<Subject> _subjects = new();

        public SubjectsPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            SubjectsGrid.ItemsSource = _subjects;
            LoadSubjects();
        }

        private async void LoadSubjects()
        {
            try
            {
                var subjects = await _apiService.GetSubjectsAsync();
                if (subjects != null)
                {
                    _subjects.Clear();
                    foreach (var subject in subjects)
                    {
                        _subjects.Add(subject);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки предметов: {ex.Message}");
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSubjects();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddSubjectWindow(_apiService);
            addWindow.Owner = Window.GetWindow(this);

            if (addWindow.ShowDialog() == true)
            {
                LoadSubjects();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is Subject selectedSubject)
            {
                var editWindow = new EditSubjectWindow(_apiService, selectedSubject);
                editWindow.Owner = Window.GetWindow(this);

                if (editWindow.ShowDialog() == true)
                {
                    LoadSubjects();
                }
            }
            else
            {
                MessageBox.Show("Выберите предмет для редактирования");
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is Subject selectedSubject)
            {
                var result = MessageBox.Show(
                    $"Удалить предмет {selectedSubject.Name}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var success = await _apiService.DeleteSubjectAsync(selectedSubject.Id);
                        if (success)
                        {
                            MessageBox.Show("Предмет удален");
                            LoadSubjects();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка при удалении предмета");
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
                MessageBox.Show("Выберите предмет для удаления");
            }
        }

        private async void BtnViewFiles_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is Subject selectedSubject)
            {
                try
                {
                    var files = await _apiService.GetSubjectFilesAsync(selectedSubject.Id);
                    if (files != null && files.Count > 0)
                    {
                        string fileList = string.Join("\n", files.Select(f => f.OriginalFileName));
                        MessageBox.Show($"Файлы предмета {selectedSubject.Name}:\n\n{fileList}",
                            $"Файлы ({files.Count} шт.)");
                    }
                    else
                    {
                        MessageBox.Show("Нет файлов для этого предмета");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Выберите предмет");
            }
        }
    }
}