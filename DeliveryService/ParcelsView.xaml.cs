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
    /// Interaction logic for ParcelsView.xaml
    /// </summary>
    public partial class ParcelsView : UserControl
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();
        private readonly User _currentUser;

        public ParcelsView(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadParcels();
        }

        private void LoadParcels()
        {
            dgParcels.ItemsSource = con.Parcels
                .Select(p => new
                {
                    p.ParcelId,
                    p.OrderId,
                    p.Weight,
                    p.ShippingFee,
                    Status = p.Status,
                    AssignedToNavigation = p.AssignedToNavigation
                })
                .ToList();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadParcels();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var form = new ParcelForm();
            if (form.ShowDialog() == true)
            {
                var parcel = new Parcel
                {
                    OrderId = form.Parcel.OrderId,
                    Weight = form.Parcel.Weight,
                    ShippingFee = form.Parcel.ShippingFee,
                    StatusId = form.Parcel.StatusId,
                    AssignedTo = form.Parcel.AssignedTo
                };

                con.Parcels.Add(parcel);
                con.SaveChanges();
                LoadParcels();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgParcels.SelectedItem is Parcel selected)
            {
                var parcelId = selected.ParcelId;
                var parcel = con.Parcels.FirstOrDefault(p => p.ParcelId == parcelId);

                if (parcel != null)
                {
                    var form = new ParcelForm(parcel);
                    if (form.ShowDialog() == true)
                    {
                        parcel.OrderId = form.Parcel.OrderId;
                        parcel.Weight = form.Parcel.Weight;
                        parcel.ShippingFee = form.Parcel.ShippingFee;
                        parcel.StatusId = form.Parcel.StatusId;
                        parcel.AssignedTo = form.Parcel.AssignedTo;

                        con.SaveChanges();
                        LoadParcels();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn Parcel để sửa!");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgParcels.SelectedItem is Parcel selected)
            {
                var parcelId = selected.ParcelId;
                var parcel = con.Parcels.FirstOrDefault(p => p.ParcelId == parcelId);

                if (parcel != null)
                {
                    if (MessageBox.Show("Bạn có chắc muốn xóa Parcel này?",
                                        "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        con.Parcels.Remove(parcel);
                        con.SaveChanges();
                        LoadParcels();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn Parcel để xóa!");
            }
        }
    }
}
