using System.Windows;
using System.Windows.Controls;
using CMCS.Models;

namespace CMCS.Views
{
    public partial class LoginPage : Page
    {
        private MainWindow _mainWindow;

        public LoginPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown(); 
        }


        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            
            UserRole role = UserRole.Lecturer; 
            switch ((RoleComboBox.SelectedItem as ComboBoxItem).Content.ToString())
            {
                case "Lecturer":
                    role = UserRole.Lecturer;
                    break;
                case "Coordinator":
                    role = UserRole.Coordinator;
                    break;
                case "Academic Manager":
                    role = UserRole.AcademicManager;
                    break;
            }

           
            var user = new User
            {
                Username = username,
                Password = password,  
                Role = role,
                FullName = username,  
                Email = email         
            };

            
            switch (role)
            {
                case UserRole.Lecturer:
                    _mainWindow.MainFrame.Navigate(new LecturerPage(_mainWindow, user));
                    break;
                case UserRole.Coordinator:
                    _mainWindow.MainFrame.Navigate(new CoordinatorPage(_mainWindow, user));
                    break;
                case UserRole.AcademicManager:
                    _mainWindow.MainFrame.Navigate(new ManagerPage(_mainWindow, user));
                    break;
            }
        }
    }
}
