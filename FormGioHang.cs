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
    public partial class FormGioHang: Form
    {
        public int maND { get; set; }
        public FormGioHang()
        {
            InitializeComponent();
        }

        public void FormGioHang_Load(object sender, EventArgs e)
        {
            ReloadGioHang();
        }

        public void ReloadGioHang()
        {
            flowLayoutPanelCart.Controls.Clear();
            HienThiGioHang();
            lblTongTienCart.Text = TongTien().ToString();
        }


        public List<GioHang> LayDanhSachSanPhamGioHang()
        {
            List<GioHang> danhSach = new List<GioHang>();
            using (SqlConnection connection = Global.GetConnection())
            {
                string query = "SELECT MaGioHang, MaNguoiDung, MaSP, TenSP, DonGia, SoLuong, GhiChu, HinhAnh FROM GioHang where MaNguoiDung = @maND";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@maND", maND);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        GioHang sp = new GioHang()
                        {
                            MaGioHang = reader.GetInt32(0),
                            MaNguoiDung = reader.GetInt32(1),
                            MaSP = reader.GetInt32(2),
                            TenSP = reader.GetString(3),
                            DonGia = reader.GetDecimal(4),
                            SoLuong = reader.GetInt32(5),
                            GhiChu = reader.GetString(6),
                            HinhAnh = reader.GetString(7)
                        };
                        danhSach.Add(sp);
                    }
                }
            }
            return danhSach;
        }
        private void HienThiGioHang()
        {
            List<GioHang> danhSachGioHang = LayDanhSachSanPhamGioHang();
            foreach (var item in danhSachGioHang)
            {
                FormCartItem productItem = new FormCartItem();
                productItem.SetCart(item);
                flowLayoutPanelCart.Controls.Add(productItem);
            }
        }

        private decimal TongTien()
        {
            decimal tongTien = 0;
            using(SqlConnection connection = Global.GetConnection())
            {
                string query = "SELECT SUM(DonGia) FROM GioHang WHERE MaNguoiDung = @maND";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@maND", maND);
                object result = command.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    tongTien = Convert.ToDecimal(result);
                }
                return tongTien;
            }
           
        }

        private void btnThanhToanCart_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thanh toán không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                int maHD;
                using (SqlConnection connection = Global.GetConnection())
                {
                    string query = @"
                INSERT INTO HoaDon (MaKhachHang, NgayLap, TongTien)
                VALUES (@maND, @ngayLap, @tongTien);
                SELECT SCOPE_IDENTITY();";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@maND", maND);
                    command.Parameters.AddWithValue("@ngayLap", DateTime.Now);
                    command.Parameters.AddWithValue("@tongTien", TongTien());
                    maHD = Convert.ToInt32(command.ExecuteScalar());

                    foreach (var sp in LayDanhSachSanPhamGioHang())
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO ChiTietHoaDon (MaHD, MaSP, TenSP, DonGia, SoLuong, GhiChu, ThanhTien)
                    VALUES (@MaHD, @MaSP, @TenSP, @DonGia, @SoLuong, @GhiChu, @ThanhTien);", connection))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHD);
                            cmd.Parameters.AddWithValue("@MaSP", sp.MaSP);
                            cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
                            cmd.Parameters.AddWithValue("@DonGia", sp.DonGia);
                            cmd.Parameters.AddWithValue("@SoLuong", sp.SoLuong);
                            cmd.Parameters.AddWithValue("@GhiChu", sp.GhiChu ?? "");
                            cmd.Parameters.AddWithValue("@ThanhTien", sp.DonGia);
                            cmd.ExecuteNonQuery();
                        }
                    }


                    string query2 = "DELETE FROM GioHang WHERE MaNguoiDung = @maND";
                    SqlCommand command2 = new SqlCommand(query2, connection);
                    command2.Parameters.AddWithValue("@maND", maND);
                    command2.ExecuteNonQuery();
                }

                MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HoaDon formHoaDon = new HoaDon(maHD);
                formHoaDon.Show();
                this.Close();
            }
        }

        private void iconPictureBoxLoadCart_Click(object sender, EventArgs e)
        {
            ReloadGioHang();
        }
    }
}
