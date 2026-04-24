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
using Microsoft.Reporting.WinForms;

namespace Shopmini
{
    public partial class HoaDon : Form
    {
        public int maHD { get; set; }
        public HoaDon(int MaHD)
        {
            InitializeComponent();
            this.maHD = MaHD;
        }


        private void HoaDon_Load(object sender, EventArgs e)
        {

            reportHoaDon.LocalReport.ReportPath = "ReportHoaDon.rdlc";
            DataTable dt = layDanhSachChiTietHoaDon();
            ReportDataSource reportDataSource = new ReportDataSource("DataSet1", dt);
            reportHoaDon.LocalReport.DataSources.Clear();
            reportHoaDon.LocalReport.DataSources.Add(reportDataSource);
            this.reportHoaDon.RefreshReport();

        }

        DataTable layDanhSachChiTietHoaDon()
        {
            using (SqlConnection conn = Global.GetConnection())
            {
                string sql = "SELECT * FROM ChiTietHoaDon WHERE MaHD = @MaHD";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
