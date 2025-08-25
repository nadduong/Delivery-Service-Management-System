using DeliveryService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DeliveryService
{
    public partial class ReportsView : UserControl
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();
        private readonly User _currentUser;

        public ReportsView(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            InitializeDatePickers();
        }

        private void InitializeDatePickers()
        {
            dpFromDate.SelectedDate = DateTime.Now.AddDays(-30);
            dpToDate.SelectedDate = DateTime.Now;

            // Add event handlers for auto-refresh
            dpFromDate.SelectedDateChanged += (s, e) => 
            {
                if (dpFromDate.SelectedDate.HasValue && dpToDate.SelectedDate.HasValue)
                {
                    GenerateSummaryReport(dpFromDate.SelectedDate.Value, dpToDate.SelectedDate.Value);
                }
            };
            
            dpToDate.SelectedDateChanged += (s, e) => 
            {
                if (dpFromDate.SelectedDate.HasValue && dpToDate.SelectedDate.HasValue)
                {
                    GenerateSummaryReport(dpFromDate.SelectedDate.Value, dpToDate.SelectedDate.Value);
                }
            };
        }

        private void btnGenerateReport_Click(object sender, RoutedEventArgs e)
        {
            if (dpFromDate.SelectedDate == null || dpToDate.SelectedDate == null)
            {
                MessageBox.Show("Vui lòng chọn khoảng thời gian!");
                return;
            }

            var fromDate = dpFromDate.SelectedDate.Value;
            var toDate = dpToDate.SelectedDate.Value;

            if (fromDate > toDate)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                return;
            }

            GenerateSummaryReport(fromDate, toDate);
            GenerateStaffPerformanceReport(fromDate, toDate);
            GenerateDailyStatsReport(fromDate, toDate);
        }

        private void GenerateSummaryReport(DateTime fromDate, DateTime toDate)
        {
            // Tổng đơn hàng
            var totalOrders = con.Orders
                .Count(o => o.OrderDate >= fromDate && o.OrderDate <= toDate);
            txtTotalOrders.Text = totalOrders.ToString();

            // Đã giao thành công
            var deliveredOrders = con.Parcels
                .Count(p => p.Status.StatusName == "Delivered" &&
                           p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                   dl.UpdatedAt >= fromDate && dl.UpdatedAt <= toDate));
            txtDeliveredOrders.Text = deliveredOrders.ToString();

            // Tổng khối lượng
            var totalWeight = con.Parcels
                .Where(p => p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                    dl.UpdatedAt >= fromDate && dl.UpdatedAt <= toDate))
                .Sum(p => p.Weight);
            txtTotalWeight.Text = totalWeight.ToString("F1");

            // Tổng doanh thu
            var totalRevenue = con.Parcels
                .Where(p => p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                    dl.UpdatedAt >= fromDate && dl.UpdatedAt <= toDate))
                .Sum(p => p.ShippingFee);
            txtTotalRevenue.Text = totalRevenue.ToString("N0");
        }

        private void GenerateStaffPerformanceReport(DateTime fromDate, DateTime toDate)
        {
            var deliveryStaffRoleId = con.Roles
                .Where(r => r.RoleName == "Delivery Staff")
                .Select(r => r.RoleId)
                .FirstOrDefault();

            var staffPerformance = con.Users
                .Where(u => u.RoleId == deliveryStaffRoleId)
                .Select(staff => new
                {
                    StaffName = staff.FullName,
                    DeliveredCount = staff.Parcels.Count(p => p.Status.StatusName == "Delivered" &&
                                                             p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                                                     dl.UpdatedAt >= fromDate && dl.UpdatedAt <= toDate)),
                    TotalWeight = staff.Parcels.Where(p => p.Status.StatusName == "Delivered" &&
                                                          p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                                                  dl.UpdatedAt >= fromDate && dl.UpdatedAt <= toDate))
                                              .Sum(p => p.Weight),
                    TotalParcels = staff.Parcels.Count(p => p.DeliveryLogs.Any(dl => dl.UpdatedAt >= fromDate && dl.UpdatedAt <= toDate)),
                    Salary = staff.Salaries.Where(s => s.Month >= fromDate.Month && s.Month <= toDate.Month &&
                                                      s.Year >= fromDate.Year && s.Year <= toDate.Year)
                                          .Sum(s => s.SalaryAmount)
                })
                .Select(sp => new
                {
                    sp.StaffName,
                    sp.DeliveredCount,
                    sp.TotalWeight,
                    SuccessRate = sp.TotalParcels > 0 ? (double)sp.DeliveredCount / sp.TotalParcels * 100 : 0,
                    sp.Salary
                })
                .ToList();

            dgStaffPerformance.ItemsSource = staffPerformance;
        }

        private void GenerateDailyStatsReport(DateTime fromDate, DateTime toDate)
        {
            var dailyStats = new List<object>();

            for (var date = fromDate.Date; date <= toDate.Date; date = date.AddDays(1))
            {
                var dayStart = date;
                var dayEnd = date.AddDays(1).AddSeconds(-1);

                var orderCount = con.Orders.Count(o => o.OrderDate >= dayStart && o.OrderDate <= dayEnd);
                var parcelCount = con.Parcels.Count(p => p.Order.OrderDate >= dayStart && p.Order.OrderDate <= dayEnd);
                
                var deliveredCount = con.Parcels.Count(p => p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                                                    dl.UpdatedAt >= dayStart && dl.UpdatedAt <= dayEnd));
                
                var failedCount = con.Parcels.Count(p => p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Failed" &&
                                                                                 dl.UpdatedAt >= dayStart && dl.UpdatedAt <= dayEnd));
                
                var totalWeight = con.Parcels.Where(p => p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                                                 dl.UpdatedAt >= dayStart && dl.UpdatedAt <= dayEnd))
                                            .Sum(p => p.Weight);
                
                var revenue = con.Parcels.Where(p => p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                                             dl.UpdatedAt >= dayStart && dl.UpdatedAt <= dayEnd))
                                        .Sum(p => p.ShippingFee);

                dailyStats.Add(new
                {
                    Date = date,
                    OrderCount = orderCount,
                    ParcelCount = parcelCount,
                    DeliveredCount = deliveredCount,
                    FailedCount = failedCount,
                    TotalWeight = totalWeight,
                    Revenue = revenue
                });
            }

            dgDailyStats.ItemsSource = dailyStats;
        }

        private void btnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng xuất Excel sẽ được implement sau!");
        }
    }
}
