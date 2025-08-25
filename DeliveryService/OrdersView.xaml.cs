using DeliveryService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DeliveryService
{
    /// <summary>
    /// Interaction logic for OrdersView.xaml
    /// </summary>
    public partial class OrdersView : UserControl
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();
        private readonly User _currentUser;

        public OrdersView(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadOrders();
        }

        private void LoadOrders()
        {
            dgOrders.ItemsSource = con.Orders.ToList();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var form = new OrderForm();
            if (form.ShowDialog() == true)
            {
                con.Orders.Add(form.Order);  // Lấy Order từ form
                con.SaveChanges();
                LoadOrders();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Order selected)
            {
                var form = new OrderForm(selected);
                if (form.ShowDialog() == true)
                {
                    selected.CustomerName = form.Order.CustomerName;
                    selected.CustomerAddress = form.Order.CustomerAddress;
                    selected.OrderDate = form.Order.OrderDate;
                    
                    con.SaveChanges();
                    LoadOrders();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn Order để sửa!");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Order selected)
            {
                // Kiểm tra nếu Order có Parcel
                bool hasParcels = con.Parcels.Any(p => p.OrderId == selected.OrderId);
                if (hasParcels)
                {
                    MessageBox.Show("Không thể xóa Order này vì đã có Parcels liên quan!");
                    return;
                }

                if (MessageBox.Show("Bạn có chắc muốn xóa đơn hàng này?",
                                    "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    con.Orders.Remove(selected);
                    con.SaveChanges();
                    LoadOrders();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn đơn hàng để xóa!");
            }
        }
    }
}
