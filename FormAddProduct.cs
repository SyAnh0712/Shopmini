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

    public partial class FormAddProduct: Form
    {
        

        public FormAddProduct()
        {
            InitializeComponent();

            LoadLoaiSpComboBoxes();
            LoadNccComboBoxes();
        }

        private void FormAddProduct_Load(object sender, EventArgs e)
        {
            
        }

        private void txbGiaSpFormAddProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void txbSoLuongFormAddProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void txbUrlImageFormAddProduct_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txbUrlImageFormAddProduct.Text))
            {
                try
                {
                    ptbFormAddProduct.Load(txbUrlImageFormAddProduct.Text);
                    ptbFormAddProduct.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch
                {
                    MessageBox.Show("Không thể tải hình ảnh từ URL này. Vui lòng kiểm tra lại URL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadLoaiSpComboBoxes()
        {

            using (SqlConnection conn = Global.GetConnection())
            {

                SqlDataAdapter daLoai = new SqlDataAdapter("SELECT MaLoai, TenLoai FROM LoaiSanPham", conn);
                DataTable dtLoai = new DataTable();
                daLoai.Fill(dtLoai);
                cbbLoaiSpFormAddProduct.DataSource = dtLoai;
                cbbLoaiSpFormAddProduct.DisplayMember = "TenLoai";
                cbbLoaiSpFormAddProduct.ValueMember = "MaLoai";
            }

        }

        private void LoadNccComboBoxes()
        {
            using (SqlConnection conn = Global.GetConnection())
            {
                SqlDataAdapter daNCC = new SqlDataAdapter("SELECT MaNCC, TenNCC FROM NhaCungCap", conn);
                DataTable dtNCC = new DataTable();
                daNCC.Fill(dtNCC);
                cbbNccFormAddProduct.DataSource = dtNCC;
                cbbNccFormAddProduct.DisplayMember = "TenNCC";
                cbbNccFormAddProduct.ValueMember = "MaNCC";
            }
        }

        private void iconAddLoaiSpFormAddProduct_Click(object sender, EventArgs e)
        {
            FormLoaiSanPham formLoaiSanPham = new FormLoaiSanPham();
            formLoaiSanPham.Show();
        }

        private void iconAddNccFormAddProduct_Click(object sender, EventArgs e)
        {
            FormNhaCungCap formNhaCungCap = new FormNhaCungCap();
            formNhaCungCap.Show();
        }

        private void btnAddSanPham_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Global.GetConnection())
            {

                string query = @"INSERT INTO SanPham (TenSP, GiaBan, SoLuong, MaLoai, MaNCC, HinhAnh)
                             VALUES (@TenSP, @GiaBan, @SoLuong, @MaLoai, @MaNCC, @HinhAnh)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenSP", txtNameFormAddProduct.Text);
                cmd.Parameters.AddWithValue("@GiaBan", Convert.ToDecimal(txbGiaSpFormAddProduct.Text));
                cmd.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(txbSoLuongFormAddProduct.Text));
                cmd.Parameters.AddWithValue("@MaLoai", cbbLoaiSpFormAddProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@MaNCC", cbbNccFormAddProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@HinhAnh", txbUrlImageFormAddProduct.Text);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm sản phẩm thành công!");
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
