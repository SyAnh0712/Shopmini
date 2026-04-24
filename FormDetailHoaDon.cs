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
    public partial class FormDetailHoaDon : Form
    {
        public int maHD { get; set; }
        public FormDetailHoaDon(int MaHD)
        {
            this.maHD = MaHD;
            InitializeComponent();
            loadData();
        }

        private void FormDetailHoaDon_Load(object sender, EventArgs e)
        {

        }
        void loadData()
        {
            using (SqlConnection conn = Global.GetConnection())
            {
                string sql = "SELECT * FROM ChiTietHoaDon WHERE MaHD = @MaHD";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgrvDetailHoaDon.DataSource = dt;
            }
        }
        }
}
