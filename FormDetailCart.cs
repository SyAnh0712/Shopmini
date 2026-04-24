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
    public partial class FormDetailCart: Form
    {
        private int soLuong ;
        private int giaTB;
        private decimal giaBanDau;
        private int slMax;
        private GioHang gioHang;
        private int maSP;
        public FormDetailCart(GioHang gh)
        {
            InitializeComponent();
            this.gioHang = gh;
            this.maSP = gh.MaSP;
            this.slMax = LaySoLuong();
            this.soLuong = gh.SoLuong;
            lblTenSanPhamDetailCart.Text = gh.TenSP;
            lblGiaDetailCart.Text = gh.DonGia.ToString();
            lblSoLuongDetailCart.Text = gh.SoLuong.ToString();
            this.giaBanDau = gh.DonGia;
            this.giaTB = (int)giaBanDau / gh.SoLuong;
            txbGhiChuDetailCart.Text = gh.GhiChu;
            if (!string.IsNullOrEmpty(gh.HinhAnh))
            {
                try
                {
                    ptbDetailCart.Load(gh.HinhAnh);
                    ptbDetailCart.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch
                {
                }
            }
        }

        private void FormDetailCart_Load(object sender, EventArgs e)
        {

        }

        private int LaySoLuong()
        {
            int soLuongProduct = 0;

            using (SqlConnection conn = Global.GetConnection())
            {
                string query = "SELECT SoLuong FROM SanPham WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    soLuongProduct = reader.GetInt32(0);
                }
            }
            return soLuongProduct;

        }

        private void iconButtonGiamDetailCart_Click(object sender, EventArgs e)
        {
          
            if (soLuong > 1)
            {
                soLuong--;
                lblSoLuongDetailCart.Text = soLuong.ToString();
                int gia = giaTB * soLuong;
                lblGiaDetailCart.Text = gia.ToString();
            }
        }

        private void iconButtonTangDetailCart_Click(object sender, EventArgs e)
        {
            if (soLuong < slMax)
            {
                soLuong++;
                lblSoLuongDetailCart.Text = soLuong.ToString();
                int gia = giaTB * soLuong;
                lblGiaDetailCart.Text = gia.ToString();
            }
        }

        private void btnSuaCart_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn sửa sản phẩm này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = Global.GetConnection())
                { 
                    string query = @"UPDATE GioHang SET 
                              DonGia = @DonGia,
                              SoLuong = @SoLuong,
                              GhiChu = @GhiChu
                              WHERE MaSP = @MaSP AND MaNguoiDung = @MaNguoiDung";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DonGia", lblGiaDetailCart.Text);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmd.Parameters.AddWithValue("@GhiChu", txbGhiChuDetailCart.Text);
                    cmd.Parameters.AddWithValue("@MaSP", gioHang.MaSP);
                    cmd.Parameters.AddWithValue("@MaNguoiDung", gioHang.MaNguoiDung);
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cập nhật sản phẩm thành công!");
                        this.DialogResult = DialogResult.OK;
                        FormGioHang formGioHang = new FormGioHang();
                        formGioHang.ReloadGioHang();
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
                    }
                }
            }
        }

        private void btnXoaCart_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = Global.GetConnection())
                {
                    string query = "DELETE FROM GioHang WHERE MaSP = @MaSP AND MaNguoiDung = @MaNguoiDung";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSP", gioHang.MaSP);
                    cmd.Parameters.AddWithValue("@MaNguoiDung", gioHang.MaNguoiDung);
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa sản phẩm thành công!");
                        this.DialogResult = DialogResult.OK;
                        FormGioHang formGioHang = new FormGioHang();
                        formGioHang.ReloadGioHang();
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
         }
    }
}
