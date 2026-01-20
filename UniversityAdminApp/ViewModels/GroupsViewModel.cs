using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using UniversityAdminApp.Common;
using UniversityAdminApp.Models;
using UniversityAdminApp.Services;

namespace UniversityAdminApp.ViewModels
{
    public class GroupsViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private ObservableCollection<Models.Group> _groups = new();
        private Models.Group? _selectedGroup;

        public ObservableCollection<Models.Group> Groups
        {
            get => _groups;
            set => SetField(ref _groups, value);
        }

        public Models.Group? SelectedGroup
        {
            get => _selectedGroup;
            set => SetField(ref _selectedGroup, value);
        }

        public RelayCommand LoadGroupsCommand { get; }
        public RelayCommand AddGroupCommand { get; }
        public RelayCommand EditGroupCommand { get; }
        public RelayCommand DeleteGroupCommand { get; }

        public GroupsViewModel(ApiService apiService)
        {
            _apiService = apiService;

            LoadGroupsCommand = new RelayCommand(async _ => await LoadGroupsAsync());
            AddGroupCommand = new RelayCommand(_ => AddGroup());
            EditGroupCommand = new RelayCommand(_ => EditGroup());
            DeleteGroupCommand = new RelayCommand(async _ => await DeleteGroupAsync());

            LoadGroupsCommand.Execute(null);
        }

        private async Task LoadGroupsAsync()
        {
            var groups = await _apiService.GetGroupsAsync();
            if (groups != null)
            {
                Groups = new ObservableCollection<Models.Group>(groups);
            }
        }

        private void AddGroup()
        {
            MessageBox.Show("Добавление группы - функция в разработке");
        }

        private void EditGroup()
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу для редактирования");
                return;
            }
            MessageBox.Show($"Редактирование группы {SelectedGroup.Name} - функция в разработке");
        }

        private async Task DeleteGroupAsync()
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу для удаления");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить группу {SelectedGroup.Name}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _apiService.DeleteGroupAsync(SelectedGroup.Id);
                if (success)
                {
                    MessageBox.Show("Группа удалена");
                    await LoadGroupsAsync();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении группы");
                }
            }
        }
    }
}