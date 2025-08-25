using DeliveryService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DeliveryService
{
    public partial class DeliveryView : UserControl
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();
        private readonly User _currentUser;
        private Parcel _selectedParcel;

        public DeliveryView(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadUserInfo();
            LoadParcels();
            LoadStatuses();
        }

        private void LoadUserInfo()
        {
            txtUserInfo.Text = $"Nhân viên: {_currentUser.FullName} - Vai trò: {_currentUser.Role.RoleName}";
        }

        private void LoadParcels()
        {
            var parcels = con.Parcels
                .Where(p => p.AssignedTo == _currentUser.UserId)
                .Select(p => new
                {
                    p.ParcelId,
                    p.OrderId,
                    p.Weight,
                    p.ShippingFee,
                    p.StatusId,
                    p.AssignedTo,
                    Order = p.Order,
                    Status = p.Status,
                    AssignedToNavigation = p.AssignedToNavigation
                })
                .ToList();

            dgParcels.ItemsSource = parcels;
        }

        private void LoadStatuses()
        {
            cbNewStatus.ItemsSource = con.DeliveryStatuses.ToList();
            cbNewStatus.DisplayMemberPath = "StatusName";
            cbNewStatus.SelectedValuePath = "StatusId";
        }

        private void dgParcels_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgParcels.SelectedItem != null)
            {
                var selected = dgParcels.SelectedItem;
                var parcelId = (int)selected.GetType().GetProperty("ParcelId").GetValue(selected);
                
                _selectedParcel = con.Parcels.FirstOrDefault(p => p.ParcelId == parcelId);
                
                if (_selectedParcel != null)
                {
                    txtSelectedParcel.Text = $"Parcel ID: {_selectedParcel.ParcelId} - {_selectedParcel.Order.CustomerName}";
                    cbNewStatus.SelectedValue = _selectedParcel.StatusId;
                    updatePanel.Visibility = Visibility.Visible;
                }
            }
            else
            {
                updatePanel.Visibility = Visibility.Collapsed;
                _selectedParcel = null;
            }
        }

        private void btnUpdateStatus_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedParcel == null || cbNewStatus.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn kiện hàng và trạng thái mới!");
                return;
            }

            int newStatusId = (int)cbNewStatus.SelectedValue;
            
            // Kiểm tra nếu trạng thái không thay đổi
            if (_selectedParcel.StatusId == newStatusId)
            {
                MessageBox.Show("Trạng thái không có thay đổi!");
                return;
            }

            try
            {
                // Cập nhật trạng thái parcel
                _selectedParcel.StatusId = newStatusId;
                
                // Tạo delivery log
                var deliveryLog = new DeliveryLog
                {
                    ParcelId = _selectedParcel.ParcelId,
                    StatusId = newStatusId,
                    UpdatedAt = DateTime.Now,
                    UpdatedBy = _currentUser.UserId
                };

                con.DeliveryLogs.Add(deliveryLog);
                con.SaveChanges();

                MessageBox.Show("Cập nhật trạng thái thành công!");
                LoadParcels();
                updatePanel.Visibility = Visibility.Collapsed;
                _selectedParcel = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật: {ex.Message}");
            }
        }

        private void btnCancelUpdate_Click(object sender, RoutedEventArgs e)
        {
            updatePanel.Visibility = Visibility.Collapsed;
            _selectedParcel = null;
            dgParcels.SelectedItem = null;
        }
    }
}
