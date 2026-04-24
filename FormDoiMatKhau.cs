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
    public partial class FormDoiMatKhau : Form
    {

        public int maND { get; set; }
        public FormDoiMatKhau(int MaND)
        {
            this.maND = MaND;
            InitializeComponent();
            labeltest.Text = "Mã người dùng: " + maND.ToString();
        }

        private void FormDoiMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void btnHoanTat_Click(object sender, EventArgs e)
        {
           DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đổi mật khẩu không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (string.IsNullOrEmpty(txbMatKhauCu.Text) || string.IsNullOrEmpty(txbMatKhauMoi.Text) || string.IsNullOrEmpty(txbNhapLaiMatKhauMoi.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (SqlConnection connection = Global.GetConnection())
                {
                    string query = "SELECT MatKhau FROM NguoiDung WHERE MaND = @MaND";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MaND", maND);

                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string matKhauCu = reader.GetString(0);
                        if (matKhauCu == txbMatKhauCu.Text)
                        {
                            if (txbMatKhauMoi.Text == txbNhapLaiMatKhauMoi.Text)
                            {
                                reader.Close();

                                string queryUpdate = "UPDATE NguoiDung SET MatKhau = @MatKhau WHERE MaND = @MaND";
                                SqlCommand commandUpdate = new SqlCommand(queryUpdate, connection);
                                commandUpdate.Parameters.AddWithValue("@MatKhau", txbMatKhauMoi.Text);
                                commandUpdate.Parameters.AddWithValue("@MaND", maND);

                                commandUpdate.ExecuteNonQuery();
                                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Mật khẩu mới không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu cũ không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    reader.Close();
                }
            }
        }
    }
}
