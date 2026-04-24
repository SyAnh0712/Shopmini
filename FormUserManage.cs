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
    public partial class FormUserManage: UserControl
    {
        public int MaKhachHang { get; set; }
        public FormUserManage(int MaND)
        {
            this.MaKhachHang = MaND;
            InitializeComponent();
            loadHoaDon();
        }

        private void FormUserManage_Load(object sender, EventArgs e)
        {

        }
        void loadHoaDon()
        {
            SqlConnection connection = Global.GetConnection();
            string query = "SELECT * FROM HoaDon where MaKhachHang = @MaKhachHang ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MaKhachHang", MaKhachHang);
            DataTable dataTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
            dataAdapter.Fill(dataTable);
            connection.Close();
            dgrvHoaDonUser.DataSource = dataTable;
        }
        private void dgrvHoaDonUser_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvHoaDonUser.Rows[e.RowIndex].Cells["MaHD"].Value != null)
            {
                DataGridViewRow row = dgrvHoaDonUser.Rows[e.RowIndex];

                int MaHD = Convert.ToInt32(row.Cells["MaHD"].Value);

                FormDetailHoaDon formDetailHoaDon = new FormDetailHoaDon(MaHD);
                formDetailHoaDon.Show();
            }
        }
    }
}
