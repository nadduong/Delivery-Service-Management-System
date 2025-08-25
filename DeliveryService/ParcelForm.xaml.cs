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
    /// Interaction logic for ParcelForm.xaml
    /// </summary>
    public partial class ParcelForm : Window
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();

        public Parcel Parcel { get; private set; }

        // Add
        public ParcelForm()
        {
            InitializeComponent();
            LoadData();
            Parcel = new Parcel();
        }

        // Edit
        public ParcelForm(Parcel parcel) : this()
        {
            Parcel = parcel;
            cbOrder.SelectedValue = parcel.OrderId;
            txtWeight.Text = parcel.Weight.ToString();
            txtShippingFee.Text = parcel.ShippingFee.ToString("N0");
            cbStatus.SelectedValue = parcel.StatusId;
            cbAssignedTo.SelectedValue = parcel.AssignedTo;
        }

        private void LoadData()
        {
            cbOrder.ItemsSource = con.Orders.ToList();
            cbOrder.DisplayMemberPath = "CustomerName";
            cbOrder.SelectedValuePath = "OrderId";

            cbStatus.ItemsSource = con.DeliveryStatuses.ToList();
            cbStatus.DisplayMemberPath = "StatusName";
            cbStatus.SelectedValuePath = "StatusId";

            int deliveryStaffRoleId = con.Roles.Where(r => r.RoleName == "Delivery Staff")
                                               .Select(r => r.RoleId)
                                               .FirstOrDefault();

            cbAssignedTo.ItemsSource = con.Users.Where(u => u.RoleId == deliveryStaffRoleId).ToList();
            cbAssignedTo.DisplayMemberPath = "FullName";
            cbAssignedTo.SelectedValuePath = "UserId";

            // Thêm event handler để tính shipping fee tự động
            txtWeight.TextChanged += TxtWeight_TextChanged;
        }

        private void TxtWeight_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (decimal.TryParse(txtWeight.Text, out decimal weight) && weight > 0)
            {
                decimal shippingFee = CalculateShippingFee(weight);
                txtShippingFee.Text = shippingFee.ToString("N0");
            }
            else
            {
                txtShippingFee.Text = "";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbOrder.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Order!");
                return;
            }
            if (!decimal.TryParse(txtWeight.Text, out decimal weight) || weight <= 0)
            {
                MessageBox.Show("Vui lòng nhập trọng lượng hợp lệ (>0)!");
                return;
            }
            if (cbStatus.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                return;
            }

            // Tính phí vận chuyển tự động
            decimal shippingFee = CalculateShippingFee(weight);

            // Gán trực tiếp vào Parcel model
            Parcel.OrderId = (int)cbOrder.SelectedValue;
            Parcel.Weight = weight;
            Parcel.ShippingFee = shippingFee;
            Parcel.StatusId = (int)cbStatus.SelectedValue;
            Parcel.AssignedTo = cbAssignedTo.SelectedValue as int?;

            DialogResult = true;
            Close();
        }

        private decimal CalculateShippingFee(decimal weight)
        {
            // Công thức tính phí vận chuyển:
            // - Dưới 1kg: 20.000 VNĐ
            // - 1-5kg: 20.000 + (weight-1) * 10.000
            // - Trên 5kg: 60.000 + (weight-5) * 8.000

            if (weight <= 1)
                return 20000;
            else if (weight <= 5)
                return 20000 + (weight - 1) * 10000;
            else
                return 60000 + (weight - 5) * 8000;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
