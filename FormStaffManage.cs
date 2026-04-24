using GiuaKiLapTrinhTrucQuan;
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
    public partial class FormStaffManage: UserControl
    {
        public FormStaffManage()
        {
            InitializeComponent();
            loadTaiKhoan();
            loadSanPham();
            loadHoaDon();
        }

        private void FormStaffManage_Load(object sender, EventArgs e)
        {

        }
        // tai khoan
        void loadTaiKhoan()
        {
            SqlConnection connection = Global.GetConnection();


            string query = "SELECT * FROM NguoiDung where Quyen = 'KhachHang'";

            SqlCommand command = new SqlCommand(query, connection);

            DataTable dataTable = new DataTable();

            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);

            dataAdapter.Fill(dataTable);

            connection.Close();

            dgrvAccountFormStaff.DataSource = dataTable;
        }
        private void txbTimKiemTaiKhoan_TextChanged(object sender, EventArgs e)
        {
            string searchText = txbTimKiemTaiKhoan.Text.Trim();

            if (searchText == "")
            {
                loadTaiKhoan();
            }
            else
            {
                SqlConnection connection = Global.GetConnection();
                string query = "SELECT * FROM NguoiDung WHERE HoTen like '%" + searchText + "%'";
                SqlCommand command = new SqlCommand(query, connection);
                DataTable dataTable = new DataTable();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                dataAdapter.Fill(dataTable);
                connection.Close();
                dgrvAccountFormStaff.DataSource = dataTable;
            }
        }
        private void iconClearCharLoaiSanPham_Click(object sender, EventArgs e)
        {
            txbTimKiemTaiKhoan.Clear();
        }


        private void iconThemUserLoaiSanPham_Click(object sender, EventArgs e)
        {
            FormAddAccount formAddAccount = new FormAddAccount();
            if (formAddAccount.ShowDialog() == DialogResult.OK)
            {
                loadTaiKhoan();
            }
        }

        private void dgrvAccountFormStaff_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvAccountFormStaff.Rows[e.RowIndex].Cells["MaND"].Value != null)
            {
                DataGridViewRow row = dgrvAccountFormStaff.Rows[e.RowIndex];

                int maND = Convert.ToInt32(row.Cells["MaND"].Value);
                string hoTen = row.Cells["HoTen"].Value.ToString();
                string sdt = row.Cells["SDT"].Value.ToString();
                string diaChi = row.Cells["DiaChi"].Value.ToString();
                string gioiTinh = row.Cells["GioiTinh"].Value.ToString();
                string tenDangNhap = row.Cells["TenDangNhap"].Value.ToString();
                string matKhau = row.Cells["MatKhau"].Value.ToString();
                string quyen = row.Cells["Quyen"].Value.ToString();

                FormUpdateAccount formSua = new FormUpdateAccount(maND, hoTen, sdt, diaChi, gioiTinh, tenDangNhap, matKhau, quyen);
                if (formSua.ShowDialog() == DialogResult.OK)
                {
                    loadTaiKhoan();
                }
            }
        }

        //San pham
        void loadSanPham()
        {
            SqlConnection connection = Global.GetConnection();


            string query = "SELECT * FROM SanPham";

            SqlCommand command = new SqlCommand(query, connection);

            DataTable dataTable = new DataTable();

            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);

            dataAdapter.Fill(dataTable);

            connection.Close();

            dgrvSanPham.DataSource = dataTable;
        }

        private void txbTimKiemSanPham_TextChanged_1(object sender, EventArgs e)
        {
            string searchText = txbTimKiemSanPham.Text.Trim();

            if (searchText == "")
            {
                loadSanPham();
            }
            else
            {
                SqlConnection connection = Global.GetConnection();
                string query = "SELECT * FROM SanPham WHERE TenSP like '%" + searchText + "%'";
                SqlCommand command = new SqlCommand(query, connection);
                DataTable dataTable = new DataTable();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                dataAdapter.Fill(dataTable);
                connection.Close();
                dgrvSanPham.DataSource = dataTable;
            }
        }
        private void iconClearCharSanPham_Click_1(object sender, EventArgs e)
        {
            txbTimKiemSanPham.Clear();
        }

        private void iconAddSanPham_Click_1(object sender, EventArgs e)
        {
            FormAddProduct formAddProduct = new FormAddProduct();
            if (formAddProduct.ShowDialog() == DialogResult.OK)
            {
                loadSanPham();
            }
        }
        private void dgrvSanPham_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvSanPham.Rows[e.RowIndex].Cells["MaSP"].Value != null)
            {
                DataGridViewRow row = dgrvSanPham.Rows[e.RowIndex];

                int maSP = Convert.ToInt32(row.Cells["MaSP"].Value);
                string tenSP = row.Cells["TenSP"].Value.ToString();
                string giaBan = row.Cells["GiaBan"].Value.ToString();
                string soLuong = row.Cells["SoLuong"].Value.ToString();
                string maLoai = row.Cells["MaLoai"].Value.ToString();
                string maNcc = row.Cells["MaNCC"].Value.ToString();
                string urlImage = row.Cells["HinhAnh"].Value.ToString();

                FormUpdateProduct formSua = new FormUpdateProduct(maSP);
                if (formSua.ShowDialog() == DialogResult.OK)
                {
                    loadSanPham();
                }
            }
        }
       
        void loadHoaDon()
        {
            SqlConnection connection = Global.GetConnection();
            string query = "SELECT * FROM HoaDon ";
            SqlCommand command = new SqlCommand(query, connection);
            DataTable dataTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
            dataAdapter.Fill(dataTable);
            connection.Close();
            dgrvHoaDonStaff.DataSource = dataTable;
        }

        private void dgrvHoaDonStaff_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvHoaDonStaff.Rows[e.RowIndex].Cells["MaHD"].Value != null)
            {
                DataGridViewRow row = dgrvHoaDonStaff.Rows[e.RowIndex];

                int MaHD = Convert.ToInt32(row.Cells["MaHD"].Value);

                FormDetailHoaDon formDetailHoaDon = new FormDetailHoaDon(MaHD);
                formDetailHoaDon.Show();
            }
        }


    }
}
