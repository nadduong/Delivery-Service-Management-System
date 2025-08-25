using DeliveryService.Models;
using System.Linq;
using System.Windows.Controls;

namespace DeliveryService
{
    public partial class DeliveryLogsView : UserControl
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();
        private readonly User _currentUser;

        public DeliveryLogsView(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadDeliveryLogs();
        }

        private void LoadDeliveryLogs()
        {
            var logs = con.DeliveryLogs
                .OrderByDescending(l => l.UpdatedAt)
                .Select(l => new
                {
                    l.LogId,
                    l.ParcelId,
                    l.StatusId,
                    l.UpdatedAt,
                    l.UpdatedBy,
                    Parcel = l.Parcel,
                    Status = l.Status,
                    UpdatedByNavigation = l.UpdatedByNavigation
                })
                .ToList();

            dgDeliveryLogs.ItemsSource = logs;
        }
    }
}
