using GiuaKiLapTrinhTrucQuan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shopmini
{
    public partial class FormLogin: Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhapLogin_Click(object sender, EventArgs e)
        {
            string username = txbTaiKhoanLogin.Text;
            string password = txbMatKhauLogin.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu");
                return;
            }

            string hashedPassword = SecurityHelper.HashPassword(password);

            using (SqlConnection connection = Global.GetConnection())
            {
                string query = "SELECT MaND, HoTen, Quyen FROM NguoiDung WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TenDangNhap", username);
                    command.Parameters.AddWithValue("@MatKhau", hashedPassword);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        int maND = reader.GetInt32(0);
                        string hoTen = reader.GetString(1);
                        string quyen = reader.GetString(2);

                        MessageBox.Show("Đăng nhập thành công");

                        FormMain formMain = new FormMain();
                        formMain.MaND = maND;
                        formMain.HoTen = hoTen;
                        formMain.Quyen = quyen;
                        formMain.Show();
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng");
                    }
                }
            }
        }

        private void linkDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormAddAccount formAddAccount = new FormAddAccount();
            formAddAccount.Show();
        }
    }
}
