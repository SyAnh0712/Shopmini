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
    public partial class FormNhaCungCap: Form
    {
        public FormNhaCungCap()
        {
            InitializeComponent();
        }

        private void FormNhaCungCap_Load(object sender, EventArgs e)
        {

        }

        private void btnOkNhaCungCap_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Global.GetConnection())
            {

                string query = "INSERT INTO NhaCungCap (TenNCC, DiaChi , SDT) VALUES (@TenNCC, @DiaChi, @SDT)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenNCC", txbTenNhaCungCap.Text);
                cmd.Parameters.AddWithValue("@DiaChi", txbDiaChiNhaCungCap.Text);
                cmd.Parameters.AddWithValue("@SDT", txbSdtNhaCungCap.Text);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm nhà cung cấp!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void txbSdtNhaCungCap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
