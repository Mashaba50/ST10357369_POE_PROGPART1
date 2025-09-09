using System;
using System.Windows;
using System.Windows.Controls;
using CMCS.Models;

namespace CMCS.Views
{
    public partial class LecturerPage : Page
    {
        private MainWindow _mainWindow;
        private User _currentUser;

        public LecturerPage(MainWindow mainWindow, User user)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            _currentUser = user;
        }

        private void SubmitClaim_Click(object sender, RoutedEventArgs e)
        {
            string staffNumber = StaffNumberTextBox.Text.Trim();
            string hoursWorkedText = HoursWorkedTextBox.Text.Trim();
            string hourlyRateText = HourlyRateTextBox.Text.Trim();

            if (string.IsNullOrEmpty(staffNumber) || string.IsNullOrEmpty(hoursWorkedText) || string.IsNullOrEmpty(hourlyRateText))
            {
                MessageBox.Show("Please fill all fields.", "Missing Data", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(hoursWorkedText, out double hoursWorked))
            {
                MessageBox.Show("Invalid Hours Worked. Please enter a number.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!decimal.TryParse(hourlyRateText, out decimal hourlyRate))
            {
                MessageBox.Show("Invalid Hourly Rate. Please enter a number.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            decimal totalAmount = (decimal)hoursWorked * hourlyRate;

            MessageBox.Show($"Claim Submitted!\n\nStaff Number: {staffNumber}\nHours Worked: {hoursWorked}\nHourly Rate: {hourlyRate:C}\nTotal Amount: {totalAmount:C}",
                "Claim Submitted", MessageBoxButton.OK, MessageBoxImage.Information);

            
            StaffNumberTextBox.Clear();
            HoursWorkedTextBox.Clear();
            HourlyRateTextBox.Clear();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            
            _mainWindow.MainFrame.Navigate(new LoginPage(_mainWindow));
        }
    }
}
