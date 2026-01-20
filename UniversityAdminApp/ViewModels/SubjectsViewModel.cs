using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using UniversityAdminApp.Common;
using UniversityAdminApp.Models;
using UniversityAdminApp.Services;

namespace UniversityAdminApp.ViewModels
{
    public class SubjectsViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private ObservableCollection<Subject> _subjects = new();
        private Subject? _selectedSubject;

        public ObservableCollection<Subject> Subjects
        {
            get => _subjects;
            set => SetField(ref _subjects, value);
        }

        public Subject? SelectedSubject
        {
            get => _selectedSubject;
            set => SetField(ref _selectedSubject, value);
        }

        public RelayCommand LoadSubjectsCommand { get; }
        public RelayCommand AddSubjectCommand { get; }
        public RelayCommand EditSubjectCommand { get; }
        public RelayCommand DeleteSubjectCommand { get; }

        public SubjectsViewModel(ApiService apiService)
        {
            _apiService = apiService;

            LoadSubjectsCommand = new RelayCommand(async _ => await LoadSubjectsAsync());
            AddSubjectCommand = new RelayCommand(_ => AddSubject());
            EditSubjectCommand = new RelayCommand(_ => EditSubject());
            DeleteSubjectCommand = new RelayCommand(async _ => await DeleteSubjectAsync());

            LoadSubjectsCommand.Execute(null);
        }

        private async Task LoadSubjectsAsync()
        {
            var subjects = await _apiService.GetSubjectsAsync();
            if (subjects != null)
            {
                Subjects = new ObservableCollection<Subject>(subjects);
            }
        }

        private void AddSubject()
        {
            MessageBox.Show("Добавление предмета - функция в разработке");
        }

        private void EditSubject()
        {
            if (SelectedSubject == null)
            {
                MessageBox.Show("Выберите предмет для редактирования");
                return;
            }
            MessageBox.Show($"Редактирование предмета {SelectedSubject.Name} - функция в разработке");
        }

        private async Task DeleteSubjectAsync()
        {
            if (SelectedSubject == null)
            {
                MessageBox.Show("Выберите предмет для удаления");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить предмет {SelectedSubject.Name}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _apiService.DeleteSubjectAsync(SelectedSubject.Id);
                if (success)
                {
                    MessageBox.Show("Предмет удален");
                    await LoadSubjectsAsync();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении предмета");
                }
            }
        }
    }
}