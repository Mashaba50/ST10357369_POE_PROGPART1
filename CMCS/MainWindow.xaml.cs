using System.Windows;
using CMCS.Views;
using CMCS.Models;

namespace CMCS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage(this));
        }
    }
}
