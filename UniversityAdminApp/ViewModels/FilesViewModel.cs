using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using UniversityAdminApp.Common;
using UniversityAdminApp.Models;
using UniversityAdminApp.Services;

namespace UniversityAdminApp.ViewModels
{
    public class FilesViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private ObservableCollection<MaterialFile> _files = new();
        private MaterialFile? _selectedFile;

        public ObservableCollection<MaterialFile> Files
        {
            get => _files;
            set => SetField(ref _files, value);
        }

        public MaterialFile? SelectedFile
        {
            get => _selectedFile;
            set => SetField(ref _selectedFile, value);
        }

        public RelayCommand LoadFilesCommand { get; }
        public RelayCommand DownloadFileCommand { get; }
        public RelayCommand DeleteFileCommand { get; }

        public FilesViewModel(ApiService apiService)
        {
            _apiService = apiService;

            LoadFilesCommand = new RelayCommand(async _ => await LoadFilesAsync());
            DownloadFileCommand = new RelayCommand(_ => DownloadFile());
            DeleteFileCommand = new RelayCommand(async _ => await DeleteFileAsync());
        }

        private async Task LoadFilesAsync()
        {
            var subjects = await _apiService.GetSubjectsAsync();
            if (subjects != null && subjects.Count > 0)
            {
                var files = await _apiService.GetSubjectFilesAsync(subjects[0].Id);
                if (files != null)
                {
                    Files = new ObservableCollection<MaterialFile>(files);
                }
            }
        }

        private void DownloadFile()
        {
            if (SelectedFile == null)
            {
                MessageBox.Show("Выберите файл для скачивания");
                return;
            }
            MessageBox.Show($"Скачивание файла {SelectedFile.OriginalFileName} - функция в разработке");
        }

        private async Task DeleteFileAsync()
        {
            if (SelectedFile == null)
            {
                MessageBox.Show("Выберите файл для удаления");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить файл {SelectedFile.OriginalFileName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show("Удаление файла - функция в разработке");
            }
        }
    }
}