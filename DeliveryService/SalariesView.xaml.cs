using DeliveryService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DeliveryService
{
    public partial class SalariesView : UserControl
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();
        private readonly User _currentUser;
        private const decimal UNIT_PRICE_PER_KG = 15000; // 15.000 VNĐ/kg

        public SalariesView(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadControls();
            LoadSalaries();
        }

        private void LoadControls()
        {
            // Load months
            cbMonth.ItemsSource = Enumerable.Range(1, 12).ToList();
            cbMonth.SelectedItem = DateTime.Now.Month;

            // Load years
            var currentYear = DateTime.Now.Year;
            cbYear.ItemsSource = Enumerable.Range(currentYear - 2, 5).ToList();
            cbYear.SelectedItem = currentYear;

            // Add event handlers
            cbMonth.SelectionChanged += (s, e) => LoadSalaries();
            cbYear.SelectionChanged += (s, e) => LoadSalaries();
        }

        private void LoadSalaries()
        {
            int month = (int)cbMonth.SelectedItem;
            int year = (int)cbYear.SelectedItem;

            var salaries = con.Salaries
                .Where(s => s.Month == month && s.Year == year)
                .Select(s => new
                {
                    s.SalaryId,
                    s.UserId,
                    s.Month,
                    s.Year,
                    s.TotalWeight,
                    s.SalaryAmount,
                    User = s.User,
                    UnitPrice = UNIT_PRICE_PER_KG
                })
                .ToList();

            dgSalaries.ItemsSource = salaries;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSalaries();
        }

        private void btnCalculateSalary_Click(object sender, RoutedEventArgs e)
        {
            int month = (int)cbMonth.SelectedItem;
            int year = (int)cbYear.SelectedItem;

            if (MessageBox.Show($"Bạn có chắc muốn tính lương cho tháng {month}/{year}?\n" +
                              "Hành động này sẽ cập nhật lại tất cả lương của nhân viên giao hàng.",
                              "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                CalculateSalaries(month, year);
                LoadSalaries();
            }
        }

        private void CalculateSalaries(int month, int year)
        {
            try
            {
                // Lấy danh sách nhân viên giao hàng
                var deliveryStaffRoleId = con.Roles
                    .Where(r => r.RoleName == "Delivery Staff")
                    .Select(r => r.RoleId)
                    .FirstOrDefault();

                var deliveryStaff = con.Users
                    .Where(u => u.RoleId == deliveryStaffRoleId)
                    .ToList();

                // Xóa lương cũ của tháng/năm này
                var existingSalaries = con.Salaries
                    .Where(s => s.Month == month && s.Year == year)
                    .ToList();
                con.Salaries.RemoveRange(existingSalaries);

                // Tính lương mới cho từng nhân viên
                foreach (var staff in deliveryStaff)
                {
                    // Tính tổng khối lượng giao hàng thành công trong tháng
                    var deliveredParcels = con.Parcels
                        .Where(p => p.AssignedTo == staff.UserId &&
                                   p.Status.StatusName == "Delivered" &&
                                   p.DeliveryLogs.Any(dl => dl.Status.StatusName == "Delivered" &&
                                                           dl.UpdatedAt.Value.Month == month &&
                                                           dl.UpdatedAt.Value.Year == year))
                        .ToList();

                    decimal totalWeight = deliveredParcels.Sum(p => p.Weight);
                    decimal salaryAmount = totalWeight * UNIT_PRICE_PER_KG;

                    // Tạo bản ghi lương mới
                    var salary = new Salary
                    {
                        UserId = staff.UserId,
                        Month = month,
                        Year = year,
                        TotalWeight = totalWeight,
                        SalaryAmount = salaryAmount
                    };

                    con.Salaries.Add(salary);
                }

                con.SaveChanges();
                MessageBox.Show($"Đã tính lương thành công cho tháng {month}/{year}!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tính lương: {ex.Message}");
            }
        }

        private void btnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng xuất Excel sẽ được implement sau!");
        }
    }
}
