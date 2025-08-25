using DeliveryService.Models;
using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly DeliveryServiceDbContext con = new DeliveryServiceDbContext();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");
                return;
            }

            try
            {
                var user = con.Users.Include(u => u.Role)
                                    .FirstOrDefault(u => u.Username == username && u.PasswordHash == password);

                if (user == null)
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
                    return;
                }

                // Đăng nhập thành công
                MessageBox.Show($"Chào {user.FullName}! Vai trò: {user.Role.RoleName}");

                MainWindow main = new MainWindow(user);
                main.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối tới cơ sở dữ liệu.\n" + ex.Message);
            }
        }

    }
}