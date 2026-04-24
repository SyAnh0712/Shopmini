using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Shopmini
{
    public partial class DetailProduct: Form
    {
        private int soLuong = 1;
        private SanPham slMax;

        public int maSP { get; set; }
        public int maND { get; set; }

        public string hinhAnh { get; set; }
        public DetailProduct(SanPham sp , int maNguoiDung)
        {
            this.slMax = sp;
            InitializeComponent();
            this.maSP = sp.MaSP;
            this.maND = maNguoiDung;
            this.hinhAnh = sp.HinhAnh;
            lblTenSanPhamDetailProduct.Text = sp.Ten;
            lblGiaDetailProduct.Text = sp.Gia.ToString();

            if (!string.IsNullOrEmpty(sp.HinhAnh))
            {
                try
                {
                    ptbDetailProduct.Load(sp.HinhAnh);
                    ptbDetailProduct.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch
                {
                    
                }
            }

        }

        private void DetailProduct_Load(object sender, EventArgs e)
        {

        }

        private void iconButtonTangProductProduct_Click(object sender, EventArgs e)
        {

            if (soLuong < slMax.SoLuong)
            {
                soLuong++;
                lblSoLuongDetailProduct.Text = soLuong.ToString();
                int gia = (int)slMax.Gia * int.Parse(lblSoLuongDetailProduct.Text);
                lblGiaDetailProduct.Text = gia.ToString();
            }
        }

        private void iconButtonGiamDetailProduct_Click(object sender, EventArgs e)
        {
            if (soLuong > 1)
            {
                soLuong--;
                lblSoLuongDetailProduct.Text = soLuong.ToString();
                int gia = (int)slMax.Gia * int.Parse(lblSoLuongDetailProduct.Text);
                lblGiaDetailProduct.Text = gia.ToString();
            }
        }

        private void btnThemDetailProduct_Click(object sender, EventArgs e)
        {

            DialogResult result =  MessageBox.Show("Bạn muốn thêm sản phẩm này vào giỏ hàng?","Xác nhận", MessageBoxButtons.YesNo );
            if (result == DialogResult.Yes) { 
                using(SqlConnection conn = Global.GetConnection())
                {
                    string query = "INSERT INTO GioHang (MaNGuoiDung, MaSP, TenSP, DonGia, SoLuong, GhiChu , HinhAnh) VALUES (@MaNguoiDung, @MaSP, @TenSP, @DonGia,  @SoLuong, @GhiChu , @HinhAnh)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNguoiDung", maND);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    cmd.Parameters.AddWithValue("@TenSP", lblTenSanPhamDetailProduct.Text);
                    cmd.Parameters.AddWithValue("@DonGia", lblGiaDetailProduct.Text);
                    cmd.Parameters.AddWithValue("@SoLuong", lblSoLuongDetailProduct.Text);
                    cmd.Parameters.AddWithValue("@GhiChu", txbGhiChuDetailProduct.Text.Trim());
                    cmd.Parameters.AddWithValue("@HinhAnh", hinhAnh);
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Thêm sản phẩm vào giỏ hàng thành công.");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }
    }
}
