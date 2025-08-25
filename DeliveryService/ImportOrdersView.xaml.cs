using DeliveryService.Models;
using Microsoft.Win32;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace DeliveryService
{
    public partial class ImportOrdersView : UserControl
    {
        private readonly DeliveryServiceDbContext con;

        public ImportOrdersView()
        {
            InitializeComponent();
            con = new DeliveryServiceDbContext();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        private List<ImportOrderData> _importData = new List<ImportOrderData>();

        private void btnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls|All files (*.*)|*.*",
                Title = "Chọn file Excel để import"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    ImportExcelFile(openFileDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi đọc file Excel: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ImportExcelFile(string filePath)
        {
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null)
                {
                    MessageBox.Show("Không tìm thấy worksheet trong file Excel!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount < 2) // Cần ít nhất header + 1 dòng dữ liệu
                {
                    MessageBox.Show("File Excel không có dữ liệu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _importData.Clear();
                var errors = new List<string>();

                // Đọc từ dòng 2 (bỏ qua header)
                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        var customerName = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
                        var customerAddress = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
                        var orderDateStr = worksheet.Cells[row, 3].Value?.ToString()?.Trim();

                        // Validate dữ liệu
                        var validationResult = ValidateOrderData(customerName, customerAddress, orderDateStr, row);
                        if (!validationResult.IsValid)
                        {
                            errors.Add($"Dòng {row}: {validationResult.ErrorMessage}");
                            continue;
                        }

                        var orderDate = ParseOrderDate(orderDateStr);
                        _importData.Add(new ImportOrderData
                        {
                            CustomerName = customerName,
                            CustomerAddress = customerAddress,
                            OrderDate = orderDate,
                            Status = "Valid"
                        });
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Dòng {row}: Lỗi đọc dữ liệu - {ex.Message}");
                    }
                }

                // Hiển thị kết quả
                ShowImportResults(filePath, rowCount - 1, errors);
            }
        }

        private ValidationResult ValidateOrderData(string customerName, string customerAddress, string orderDateStr, int row)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                return new ValidationResult { IsValid = false, ErrorMessage = "CustomerName không được để trống" };

            if (customerName.Length < 3)
                return new ValidationResult { IsValid = false, ErrorMessage = "CustomerName phải >= 3 ký tự" };

            if (!Regex.IsMatch(customerName, @"^[\p{L}\s]+$"))
                return new ValidationResult { IsValid = false, ErrorMessage = "CustomerName chỉ được chứa chữ cái và khoảng trắng" };

            if (string.IsNullOrWhiteSpace(customerAddress))
                return new ValidationResult { IsValid = false, ErrorMessage = "CustomerAddress không được để trống" };

            if (string.IsNullOrWhiteSpace(orderDateStr))
                return new ValidationResult { IsValid = false, ErrorMessage = "OrderDate không được để trống" };

            if (!DateTime.TryParse(orderDateStr, out _))
                return new ValidationResult { IsValid = false, ErrorMessage = "OrderDate không đúng định dạng ngày tháng" };

            return new ValidationResult { IsValid = true };
        }

        private DateTime ParseOrderDate(string dateStr)
        {
            // Thử các định dạng ngày tháng phổ biến
            string[] formats = { "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "MM/dd/yyyy" };
            
            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(dateStr, format, null, System.Globalization.DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
            }

            // Nếu không parse được, thử Parse thông thường
            return DateTime.Parse(dateStr);
        }

        private void ShowImportResults(string filePath, int totalRows, List<string> errors)
        {
            var validCount = _importData.Count;
            var errorCount = errors.Count;

            // Hiển thị thông tin file
            fileInfoPanel.Visibility = Visibility.Visible;
            txtFileInfo.Text = $"File: {Path.GetFileName(filePath)}";
            txtRowCount.Text = $"Tổng: {totalRows} dòng | Hợp lệ: {validCount} | Lỗi: {errorCount}";

            // Hiển thị dữ liệu preview
            if (validCount > 0)
            {
                dgPreview.ItemsSource = _importData;
                dgPreview.Visibility = Visibility.Visible;
                placeholderPanel.Visibility = Visibility.Collapsed;

                // Hỏi người dùng có muốn import không
                var message = $"Đã đọc {validCount} dòng hợp lệ từ {totalRows} dòng.\n";
                if (errorCount > 0)
                {
                    message += $"{errorCount} dòng có lỗi sẽ được bỏ qua.\n\n";
                }
                message += "Bạn có muốn import dữ liệu này vào database không?";

                if (MessageBox.Show(message, "Xác nhận Import", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    ImportToDatabase();
                }
            }
            else
            {
                dgPreview.Visibility = Visibility.Collapsed;
                placeholderPanel.Visibility = Visibility.Visible;
                MessageBox.Show("Không có dữ liệu hợp lệ để import!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            // Hiển thị lỗi nếu có
            if (errors.Count > 0)
            {
                var errorMessage = "Các lỗi gặp phải:\n\n" + string.Join("\n", errors.Take(10));
                if (errors.Count > 10)
                {
                    errorMessage += $"\n... và {errors.Count - 10} lỗi khác";
                }
                MessageBox.Show(errorMessage, "Lỗi Import", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ImportToDatabase()
        {
            try
            {
                int importedCount = 0;
                foreach (var orderData in _importData)
                {
                    var order = new Order
                    {
                        CustomerName = orderData.CustomerName,
                        CustomerAddress = orderData.CustomerAddress,
                        OrderDate = orderData.OrderDate
                    };

                    con.Orders.Add(order);
                    importedCount++;
                }

                con.SaveChanges();
                MessageBox.Show($"Đã import thành công {importedCount} đơn hàng!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                // Reset UI
                ResetUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi import vào database: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnViewTemplate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CreateExcelTemplate();
                MessageBox.Show("Đã tạo file mẫu Excel tại Desktop!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo file mẫu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateExcelTemplate()
        {
            var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var templatePath = Path.Combine(desktopPath, "ImportOrdersTemplate.xlsx");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Orders");

                // Header
                worksheet.Cells[1, 1].Value = "CustomerName";
                worksheet.Cells[1, 2].Value = "CustomerAddress";
                worksheet.Cells[1, 3].Value = "OrderDate";

                // Style header
                using (var range = worksheet.Cells[1, 1, 1, 3])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                }

                // Sample data
                worksheet.Cells[2, 1].Value = "Nguyễn Văn A";
                worksheet.Cells[2, 2].Value = "123 Đường ABC, Quận 1, TP.HCM";
                worksheet.Cells[2, 3].Value = "01/01/2025";

                worksheet.Cells[3, 1].Value = "Trần Thị B";
                worksheet.Cells[3, 2].Value = "456 Đường XYZ, Quận 2, TP.HCM";
                worksheet.Cells[3, 3].Value = "02/01/2025";

                // Auto-fit columns
                worksheet.Cells.AutoFitColumns();

                package.SaveAs(new FileInfo(templatePath));
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            ResetUI();
        }

        private void ResetUI()
        {
            _importData.Clear();
            fileInfoPanel.Visibility = Visibility.Collapsed;
            dgPreview.Visibility = Visibility.Collapsed;
            placeholderPanel.Visibility = Visibility.Visible;
        }
    }

    public class ImportOrderData
    {
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
    }
}
