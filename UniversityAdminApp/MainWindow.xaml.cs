using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UniversityAdminApp.Services;
using UniversityAdminApp.Views;

namespace UniversityAdminApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ApiService _apiService;

        public MainWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            NavigateToUsers();
        }

        private void NavigateToUsers()
        {
            MainFrame.Navigate(new UsersPage(_apiService));
            HighlightButton(btnUsers);
        }

        private void NavigateToGroups()
        {
            MainFrame.Navigate(new GroupsPage(_apiService));
            HighlightButton(btnGroups);
        }

        private void NavigateToSubjects()
        {
            MainFrame.Navigate(new SubjectsPage(_apiService));
            HighlightButton(btnSubjects);
        }



        private void HighlightButton(Button button)
        {
            btnUsers.Background = Brushes.Transparent;
            btnUsers.Foreground = Brushes.Gray;

            btnGroups.Background = Brushes.Transparent;
            btnGroups.Foreground = Brushes.Gray;

            btnSubjects.Background = Brushes.Transparent;
            btnSubjects.Foreground = Brushes.Gray;

            button.Background = new SolidColorBrush(Color.FromArgb(255, 35, 53, 84)); 
            button.Foreground = new SolidColorBrush(Color.FromArgb(255, 100, 255, 218)); 
        }

        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUsers();
        }

        private void BtnGroups_Click(object sender, RoutedEventArgs e)
        {
            NavigateToGroups();
        }

        private void BtnSubjects_Click(object sender, RoutedEventArgs e)
        {
            NavigateToSubjects();
        }

   

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            _apiService.Logout();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}