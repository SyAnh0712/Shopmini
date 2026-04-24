using Shopmini;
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

namespace GiuaKiLapTrinhTrucQuan
{
    public partial class FormAddAccount: Form
    {
        public FormAddAccount()
        {
            InitializeComponent();
        }

        private void FormAddAccount_Load(object sender, EventArgs e)
        {

        }

        private void btnThemFormAddAccount_Click(object sender, EventArgs e)
        {
           
            string hoTen = txtNameFormAddAccount.Text.Trim();
            string sdt = txtSdtFormAddAccount.Text.Trim();
            string diaChi = txtDiaChiFormAddAccount.Text.Trim();
            string gioiTinh = cbbGioiTinhFormAddAccount.Text.Trim();
            string tenDangNhap = txtTenDangNhapFormAddAccount.Text.Trim();
            string matKhau = txtPasswordFormAddAccount.Text.Trim();
            string quyen = cbbRoleFormAddAccount.Text.Trim();

            if (hoTen == "" || sdt == "" || diaChi == "" || gioiTinh == "" || tenDangNhap == "" || matKhau == "" || quyen == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO NguoiDung (HoTen, SDT, DiaChi, GioiTinh, TenDangNhap, MatKhau, Quyen) " +
                           "VALUES (@HoTen, @SDT, @DiaChi, @GioiTinh, @TenDangNhap, @MatKhau, @Quyen)";

            using (SqlConnection conn = Global.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@HoTen", hoTen);
                cmd.Parameters.AddWithValue("@SDT", sdt);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                string hashedPassword = SecurityHelper.HashPassword(matKhau);
                cmd.Parameters.AddWithValue("@MatKhau", hashedPassword);
                cmd.Parameters.AddWithValue("@Quyen", quyen);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm người dùng thành công.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void txtSdtFormAddAccount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
