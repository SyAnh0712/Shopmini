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
    public partial class FormLoaiSanPham: Form
    {
        public FormLoaiSanPham()
        {
            InitializeComponent();
        }

        private void FormLoaiSanPham_Load(object sender, EventArgs e)
        {

        }

        private void btnOkLoaiSanPham_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Global.GetConnection())
            {

                string query = "INSERT INTO LoaiSanPham (TenLoai) VALUES (@TenLoai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenLoai", txbLoaiSanPham.Text);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm loại sản phẩm!");
                    this.DialogResult = DialogResult.OK;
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
