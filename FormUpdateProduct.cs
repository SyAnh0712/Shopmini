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
    public partial class FormUpdateProduct: Form
    {
        private int MaSP;
        private FormUpdateProduct formUpdateProduct;
        public FormUpdateProduct(int MaSP)
        {
            InitializeComponent();
            this.MaSP = MaSP;

            LoadLoaiSpComboBoxes();
            LoadNccComboBoxes();
            LoadThongTinSanPham();
        }

        private void FormUpdateProduct_Load(object sender, EventArgs e)
        {

        }
        private void LoadLoaiSpComboBoxes()
        {

            using (SqlConnection conn = Global.GetConnection())
            {

                SqlDataAdapter daLoai = new SqlDataAdapter("SELECT MaLoai, TenLoai FROM LoaiSanPham", conn);
                DataTable dtLoai = new DataTable();
                daLoai.Fill(dtLoai);
                cbbLoaiSpUpdateProduct.DataSource = dtLoai;
                cbbLoaiSpUpdateProduct.DisplayMember = "TenLoai";
                cbbLoaiSpUpdateProduct.ValueMember = "MaLoai";
            }
           
        }

        private void LoadNccComboBoxes()
        {
            using (SqlConnection conn = Global.GetConnection())
            {
                SqlDataAdapter daNCC = new SqlDataAdapter("SELECT MaNCC, TenNCC FROM NhaCungCap", conn);
                DataTable dtNCC = new DataTable();
                daNCC.Fill(dtNCC);
                cbbNccUpdateProduct.DataSource = dtNCC;
                cbbNccUpdateProduct.DisplayMember = "TenNCC";
                cbbNccUpdateProduct.ValueMember = "MaNCC";
            }
        }

        private void LoadThongTinSanPham()
        {
            using (SqlConnection conn = Global.GetConnection())
            {
                string query = "SELECT * FROM SanPham WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSP", MaSP);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txbTenSpUpdateProduct.Text = reader["TenSP"].ToString();
                    txbGiaBanUpdateProduct.Text = reader["GiaBan"].ToString();
                    txbSoLuongUpdateProduct.Text = reader["SoLuong"].ToString();
                    cbbLoaiSpUpdateProduct.SelectedValue = reader["MaLoai"];
                    cbbNccUpdateProduct.SelectedValue = reader["MaNCC"];
                    txbUrlImageFormUpdateProduct.Text = reader["HinhAnh"].ToString();
                }
            }
        }

        private void txbUrlImageFormUpdateProduct_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txbUrlImageFormUpdateProduct.Text))
            {
                try
                {
                    ptbUpdateProduct.Load(txbUrlImageFormUpdateProduct.Text);
                    ptbUpdateProduct.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch
                {
                    MessageBox.Show("Không thể tải hình ảnh từ URL này. Vui lòng kiểm tra lại URL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSuaUpdateProduct_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Global.GetConnection())
            {

                string query = @"UPDATE SanPham SET 
                             TenSP = @TenSP,
                             GiaBan = @GiaBan,
                             SoLuong = @SoLuong,
                             MaLoai = @MaLoai,
                             MaNCC = @MaNCC,
                             HinhAnh = @HinhAnh
                             WHERE MaSP = @MaSP";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenSP", txbTenSpUpdateProduct.Text);
                cmd.Parameters.AddWithValue("@GiaBan", Convert.ToDecimal(txbGiaBanUpdateProduct.Text));
                cmd.Parameters.AddWithValue("@SoLuong", Convert.ToInt32(txbSoLuongUpdateProduct.Text));
                cmd.Parameters.AddWithValue("@MaLoai", cbbLoaiSpUpdateProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@MaNCC", cbbNccUpdateProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@HinhAnh", txbUrlImageFormUpdateProduct.Text);
                cmd.Parameters.AddWithValue("@MaSP", MaSP);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật sản phẩm thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
                }
            }
        }

        private void btnXoaUpdateProduct_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = Global.GetConnection())
                {
                    string query = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSP", this.MaSP);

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
                            MessageBox.Show("Không tìm thấy sản phẩm để xóa.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
        }

        private void iconAddLoaiSpFormUpdateProduct_Click(object sender, EventArgs e)
        {
            FormLoaiSanPham formLoaiSanPham = new FormLoaiSanPham();
            if (formLoaiSanPham.ShowDialog() == DialogResult.OK)
            {
                LoadLoaiSpComboBoxes();
            }
        }

        private void iconAddNccFormUpdateProduct_Click(object sender, EventArgs e)
        {
            FormNhaCungCap formNhaCungCap = new FormNhaCungCap();
            if (formNhaCungCap.ShowDialog() == DialogResult.OK)
            {
                LoadNccComboBoxes();
            }
        }
    }
}
