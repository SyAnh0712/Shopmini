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
    public partial class FormUpdateNcc: Form
    {
        private int MaNCC;
        public FormUpdateNcc(int maNCC)
        {
            InitializeComponent();
            this.MaNCC = maNCC;
            loadThongTinNcc();
        }

        private void FormUpdateNcc_Load(object sender, EventArgs e)
        {

        }

        private void loadThongTinNcc()
        {
            using (SqlConnection conn = Global.GetConnection())
            {
                string query = "SELECT * FROM NhaCungCap WHERE MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txbUpdateTenNhaCungCap.Text = reader["TenNCC"].ToString();
                    txbDiaChiUpdateNhaCungCap.Text = reader["DiaChi"].ToString();
                    txbSdtUpdateNhaCungCap.Text = reader["SDT"].ToString();
                }
            }
        }

        private void btnSuaUpdateNhaCungCap_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Global.GetConnection())
            {

                string query = @"UPDATE NhaCungCap SET 
                             TenNCC = @TenNCC,
                             DiaChi = @DiaChi,
                             SDT = @SDT
                             WHERE MaNCC = @MaNCC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenNCC", txbUpdateTenNhaCungCap.Text);
                cmd.Parameters.AddWithValue("@DiaChi", Convert.ToDecimal(txbDiaChiUpdateNhaCungCap.Text));
                cmd.Parameters.AddWithValue("@SDT", Convert.ToInt32(txbSdtUpdateNhaCungCap.Text));
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật nhà cung cấp thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
                }
            }
        }

        private void btnXoaUpdateNhaCungCap_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = Global.GetConnection())
                {
                    string query = "DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNCC", this.MaNCC);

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
                            MessageBox.Show("Không tìm thấy nhà cung cấp để xóa.");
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
