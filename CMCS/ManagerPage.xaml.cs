using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CMCS.Models;

namespace CMCS.Views
{
    public partial class ManagerPage : Page
    {
        private MainWindow _mainWindow;
        private User _currentUser;

       
        private ObservableCollection<Claim> _claims;

        public ManagerPage(MainWindow mainWindow, User user)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _currentUser = user;

            LoadClaims();
        }

        private void LoadClaims()
        {
           
            var allClaims = new ObservableCollection<Claim>
            {
                new Claim { StaffNumber = "L001", HoursWorked = 40, HourlyRate = 250, Status = ClaimStatus.VerifiedByCoordinator },
                new Claim { StaffNumber = "L002", HoursWorked = 35, HourlyRate = 260, Status = ClaimStatus.Submitted },
                new Claim { StaffNumber = "L003", HoursWorked = 20, HourlyRate = 270, Status = ClaimStatus.VerifiedByCoordinator }
            };

           
            _claims = new ObservableCollection<Claim>(allClaims.Where(c => c.Status == ClaimStatus.VerifiedByCoordinator));

            ClaimsListView.ItemsSource = _claims;
        }

        private void VerifyClaim_Click(object sender, RoutedEventArgs e)
        {
            if (ClaimsListView.SelectedItem is Claim selectedClaim)
            {
                selectedClaim.Status = ClaimStatus.ApprovedByManager;
                MessageBox.Show($"Claim from Staff {selectedClaim.StaffNumber} has been approved.", "Claim Approved", MessageBoxButton.OK, MessageBoxImage.Information);
                _claims.Remove(selectedClaim); 
            }
            else
            {
                MessageBox.Show("Please select a claim to verify.", "No Claim Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RejectClaim_Click(object sender, RoutedEventArgs e)
        {
            if (ClaimsListView.SelectedItem is Claim selectedClaim)
            {
                selectedClaim.Status = ClaimStatus.RejectedByManager;
                MessageBox.Show($"Claim from Staff {selectedClaim.StaffNumber} has been rejected.", "Claim Rejected", MessageBoxButton.OK, MessageBoxImage.Warning);
                _claims.Remove(selectedClaim); 
            }
            else
            {
                MessageBox.Show("Please select a claim to reject.", "No Claim Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.MainFrame.Navigate(new LoginPage(_mainWindow));
        }
    }
}
