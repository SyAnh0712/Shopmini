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
    public partial class FormUpdateLoaiSanPham: Form
    {
        private int MaLoai;
        public FormUpdateLoaiSanPham(int MaLoai)
        {
            InitializeComponent();
            this.MaLoai = MaLoai;
            loadThongTinLoaiSanPham();
        }

        private void FormUpdateLoaiSanPham_Load(object sender, EventArgs e)
        {

        }

        private void loadThongTinLoaiSanPham()
        {
            using (SqlConnection conn = Global.GetConnection())
            {
                string query = "SELECT * FROM LoaiSanPham WHERE MaLoai = @MaLoai";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLoai", MaLoai);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txbUpdateLoaiSanPham.Text = reader["TenLoai"].ToString();

                }
            }
        }

        private void btnSuaLoaiSanPham_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Global.GetConnection())
            {

                string query = @"UPDATE LoaiSanPham SET 
                             TenLoai = @TenLoai
                             WHERE MaLoai = @MaLoai";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenLoai", txbUpdateLoaiSanPham.Text);
                cmd.Parameters.AddWithValue("@MaLoai", MaLoai);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật loại sản phẩm thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
                }
            }
        }

        private void btnXoaLoaiSanPham_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa loại sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = Global.GetConnection())
                {
                    string query = "DELETE FROM LoaiSanPham WHERE MaLoai = @MaLoai";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLoai", this.MaLoai);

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
                            MessageBox.Show("Không tìm thấy loại sản phẩm để xóa.");
                        }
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
