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
    public partial class FormUpdateAccount: Form
    {

        private int maND;

        public FormUpdateAccount(int maND, string hoTen, string sdt, string diaChi, string gioiTinh, string tenDangNhap, string matKhau, string quyen)
        {
            InitializeComponent();
            this.maND = maND;
            txtNameFormUpdateAccount.Text = hoTen;
            txtSdtFormUpdateAccount.Text = sdt;
            txtDiaChiFormUpdateAccount.Text = diaChi;
            string gioiTinhCbb = gioiTinh;
            if (gioiTinhCbb == "Nam")
            {
                cbbGioiTinhFormUpdateAccount.Text = "Nam";
            }
            else if (gioiTinhCbb == "Nu")
            {
                cbbGioiTinhFormUpdateAccount.Text = "Nu";
            }
            else
            {
                cbbGioiTinhFormUpdateAccount.Text = "";
            }
            txtTenDangNhapFormUpdateAccount.Text = tenDangNhap;
            txtPasswordFormUpdateAccount.Text = matKhau;
            string roleCbb = quyen;
            if (roleCbb == "Admin")
            {
                cbbRoleFormUpdateAccount.Text = "Admin";
            }
            else if (roleCbb == "NhanVien")
            {
                cbbRoleFormUpdateAccount.Text = "NhanVien";
            }
            else if (roleCbb == "KhachHang")
            {
                cbbRoleFormUpdateAccount.Text = "KhachHang";
            }
            else
            {
                cbbRoleFormUpdateAccount.Text = "";
            }

        }

        private void btnSuaFormUpdateAccount_Click(object sender, EventArgs e)
        {
            string hoTen = txtNameFormUpdateAccount.Text.Trim();
            string sdt = txtSdtFormUpdateAccount.Text.Trim();
            string diaChi = txtDiaChiFormUpdateAccount.Text.Trim();
            string gioiTinh = cbbGioiTinhFormUpdateAccount.Text.Trim();
            string tenDangNhap = txtTenDangNhapFormUpdateAccount.Text.Trim();
            string matKhau = txtPasswordFormUpdateAccount.Text.Trim();
            string quyen = cbbRoleFormUpdateAccount.Text.Trim();
            if (hoTen == "" || sdt == "" || diaChi == "" || gioiTinh == "" || tenDangNhap == "" || matKhau == "" || quyen == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = "UPDATE NguoiDung SET HoTen=@HoTen, SDT=@SDT, DiaChi=@DiaChi, GioiTinh=@GioiTinh, TenDangNhap=@TenDangNhap, MatKhau=@MatKhau, Quyen=@Quyen WHERE MaND=@MaND";

            using (SqlConnection conn = Global.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@HoTen", hoTen);
                cmd.Parameters.AddWithValue("@SDT", sdt);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@GioiTinh", gioiTinh);
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                cmd.Parameters.AddWithValue("@Quyen", quyen);
                cmd.Parameters.AddWithValue("@MaND", maND);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thành công.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnDeleteFormUpdateAccount_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = Global.GetConnection())
                {
                    string query = "DELETE FROM NguoiDung WHERE MaND = @MaND";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaND", this.maND);

                    try
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa thành công!");
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy người dùng để xóa.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
        }

        private void FormUpdateAccount_Load(object sender, EventArgs e)
        {

        }

        private void txtSdtFormUpdateAccount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
