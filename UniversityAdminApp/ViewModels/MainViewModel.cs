using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UniversityAdminApp.Common;
using UniversityAdminApp.Services;
using UniversityAdminApp.Views;

namespace UniversityAdminApp.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private object? _currentPage;

        public object? CurrentPage
        {
            get => _currentPage;
            set => SetField(ref _currentPage, value);
        }

        public RelayCommand NavigateToUsersCommand { get; }
        public RelayCommand NavigateToGroupsCommand { get; }
        public RelayCommand NavigateToSubjectsCommand { get; }
        public RelayCommand NavigateToFilesCommand { get; }
        public RelayCommand NavigateToChatsCommand { get; }
        public RelayCommand LogoutCommand { get; }

        public MainViewModel(ApiService apiService)
        {
            _apiService = apiService;

            NavigateToUsersCommand = new RelayCommand(_ => CurrentPage = new UsersViewModel(_apiService));
            NavigateToGroupsCommand = new RelayCommand(_ => CurrentPage = new GroupsViewModel(_apiService));
            NavigateToSubjectsCommand = new RelayCommand(_ => CurrentPage = new SubjectsViewModel(_apiService));
            NavigateToFilesCommand = new RelayCommand(_ => CurrentPage = new FilesViewModel(_apiService));
            NavigateToChatsCommand = new RelayCommand(_ => CurrentPage = new ChatsViewModel(_apiService));
            LogoutCommand = new RelayCommand(_ => Logout());

            CurrentPage = new UsersViewModel(_apiService);
        }

        private void Logout()
        {
            _apiService.Logout();
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow)
                    window.Close();
            }
        }
    }
}
