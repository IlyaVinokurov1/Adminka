using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using UniversityAdminApp.Common;
using UniversityAdminApp.Models;
using UniversityAdminApp.Services;

namespace UniversityAdminApp.ViewModels
{
    public class ChatsViewModel : ViewModelBase
    {
        private readonly ApiService _apiService;
        private ObservableCollection<Chat> _chats = new();
        private Chat? _selectedChat;

        public ObservableCollection<Chat> Chats
        {
            get => _chats;
            set => SetField(ref _chats, value);
        }

        public Chat? SelectedChat
        {
            get => _selectedChat;
            set => SetField(ref _selectedChat, value);
        }

        public RelayCommand LoadChatsCommand { get; }
        public RelayCommand OpenChatCommand { get; }

        public ChatsViewModel(ApiService apiService)
        {
            _apiService = apiService;

            LoadChatsCommand = new RelayCommand(async _ => await LoadChatsAsync());
            OpenChatCommand = new RelayCommand(_ => OpenChat());

            LoadChatsCommand.Execute(null);
        }

        private async Task LoadChatsAsync()
        {
            var chats = await _apiService.GetChatsAsync();
            if (chats != null)
            {
                Chats = new ObservableCollection<Chat>(chats);
            }
        }

        private void OpenChat()
        {
            if (SelectedChat == null)
            {
                MessageBox.Show("Выберите чат для просмотра");
                return;
            }
            MessageBox.Show($"Открытие чата {SelectedChat.Name} - функция в разработке");
        }
    }
}