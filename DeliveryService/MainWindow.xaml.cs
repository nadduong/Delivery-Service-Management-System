using DeliveryService.Models;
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

namespace DeliveryService
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            SetupMenuByRole();
        }

        private void SetupMenuByRole()
        {
            // Admin: full quyền
            // Manager: Orders, Parcels, Reports, Import, Logs
            // Staff: Delivery (cập nhật trạng thái), Logs

            if (_currentUser.Role.RoleName == "Delivery Staff")
            {
                btnOrders.Visibility = Visibility.Collapsed;
                btnParcels.Visibility = Visibility.Collapsed;
                btnSalaries.Visibility = Visibility.Collapsed;
                btnReports.Visibility = Visibility.Collapsed;
                btnImport.Visibility = Visibility.Collapsed;
            }
            else if (_currentUser.Role.RoleName == "Operation Manager")
            {
                btnSalaries.Visibility = Visibility.Collapsed; // Manager không xem lương
            }
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new OrdersView(_currentUser);
        }

        private void btnParcels_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new ParcelsView(_currentUser);
        }

        private void btnDelivery_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new DeliveryView(_currentUser);
        }

        private void btnLogs_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new DeliveryLogsView(_currentUser);
        }

        private void btnSalaries_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new SalariesView(_currentUser);
        }

        private void btnReports_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new ReportsView(_currentUser);
        }

        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new ImportOrdersView();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}