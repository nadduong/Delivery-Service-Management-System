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
    /// Interaction logic for OrderForm.xaml
    /// </summary>
    public partial class OrderForm : Window
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();

        public Order Order { get; private set; }

        // Add
        public OrderForm()
        {
            InitializeComponent();
            Order = new Order(); 
        }

        // Edit
        public OrderForm(Order order) : this()
        {
            Order = order; 

            txtCustomerName.Text = order.CustomerName;
            txtCustomerAddress.Text = order.CustomerAddress;
            dpOrderDate.SelectedDate = order.OrderDate;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validate CustomerName
            string name = txtCustomerName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || !System.Text.RegularExpressions.Regex.IsMatch(name, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Tên khách hàng phải >= 3 ký tự và chỉ chứa chữ cái!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerAddress.Text))
            {
                MessageBox.Show("Địa chỉ không được để trống!");
                return;
            }

            if (dpOrderDate.SelectedDate == null || dpOrderDate.SelectedDate > DateTime.Now)
            {
                MessageBox.Show("Ngày đơn hàng không hợp lệ!");
                return;
            }

            // Gán trực tiếp vào model Order
            Order.CustomerName = name;
            Order.CustomerAddress = txtCustomerAddress.Text.Trim();
            Order.OrderDate = dpOrderDate.SelectedDate.Value;

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}