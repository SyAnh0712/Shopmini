using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using GiuaKiLapTrinhTrucQuan;

namespace Shopmini
{
    public partial class FormAdminManage : UserControl
    {
        public FormAdminManage()
        {
            InitializeComponent();
            loadTaiKhoan();
            loadSanPham();
            loadLoaiSanPham();
            loadNhaCungCap();
            loadHoaDon();
        }


        // tai khoan
        void loadTaiKhoan()
        {
            SqlConnection connection = Global.GetConnection();


            string query = "SELECT * FROM NguoiDung";

            SqlCommand command = new SqlCommand(query, connection);

            DataTable dataTable = new DataTable();

            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);

            dataAdapter.Fill(dataTable);

            connection.Close();

            dgrvAccountFormAdmin.DataSource = dataTable;
        }

        private void txbTimKiemFormAdmin_TextChanged(object sender, EventArgs e)
        {
            string searchText = txbTimKiemLoaiSanPham.Text.Trim();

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
                dgrvAccountFormAdmin.DataSource = dataTable;
            }
        }

        private void iconClearCharFormAdmin_Click(object sender, EventArgs e)
        {
            txbTimKiemLoaiSanPham.Clear();
        }

        private void iconThemUserFormAdmin_Click(object sender, EventArgs e)
        {
            FormAddAccount formAddAccount = new FormAddAccount();
            if (formAddAccount.ShowDialog() == DialogResult.OK)
            {
                loadTaiKhoan();
            }
        }

        private void dgrvAccountFormAdmin_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvAccountFormAdmin.Rows[e.RowIndex].Cells["MaND"].Value != null)
            {
                DataGridViewRow row = dgrvAccountFormAdmin.Rows[e.RowIndex];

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

        private void txbTimKiemSanPham_TextChanged(object sender, EventArgs e)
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
        private void iconClearCharSanPham_Click(object sender, EventArgs e)
        {
            txbTimKiemSanPham.Clear();
        }

        private void iconAddSanPham_Click(object sender, EventArgs e)
        {
            FormAddProduct formAddProduct = new FormAddProduct();
            if (formAddProduct.ShowDialog() == DialogResult.OK)
            {
                loadSanPham();
            }
        }

        private void dgrvSanPham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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

        //load loai san pham
        void loadLoaiSanPham()
        {
            SqlConnection connection = Global.GetConnection();


            string query = "SELECT * FROM LoaiSanPham";

            SqlCommand command = new SqlCommand(query, connection);

            DataTable dataTable = new DataTable();

            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);

            dataAdapter.Fill(dataTable);

            connection.Close();

            dgrvLoaiSanPham.DataSource = dataTable;
        }

        private void txbLoaiSanPham_TextChanged(object sender, EventArgs e)
        {
            string searchText = txbLoaiSanPham.Text.Trim();

            if (searchText == "")
            {
                loadLoaiSanPham();
            }
            else
            {
                SqlConnection connection = Global.GetConnection();
                string query = "SELECT * FROM LoaiSanPham WHERE TenLoai like '%" + searchText + "%'";
                SqlCommand command = new SqlCommand(query, connection);
                DataTable dataTable = new DataTable();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                dataAdapter.Fill(dataTable);
                connection.Close();
                dgrvLoaiSanPham.DataSource = dataTable;
            }
        }

        private void iconPicturerLoaiSanPham_Click(object sender, EventArgs e)
        {
            txbLoaiSanPham.Clear();
        }

        private void iconLoaiSanPham_Click(object sender, EventArgs e)
        {
            FormLoaiSanPham formLoaiSanPham = new FormLoaiSanPham();
            if (formLoaiSanPham.ShowDialog() == DialogResult.OK)
            {
                loadLoaiSanPham();
            }
        }

        private void dgrvLoaiSanPham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvSanPham.Rows[e.RowIndex].Cells["MaLoai"].Value != null)
            {
                DataGridViewRow row = dgrvLoaiSanPham.Rows[e.RowIndex];

                int MaLoai = Convert.ToInt32(row.Cells["MaLoai"].Value);
                string tenLoai = row.Cells["TenLoai"].Value.ToString();

                FormUpdateLoaiSanPham formUpdateLoaiSanPham = new FormUpdateLoaiSanPham(MaLoai);
                if (formUpdateLoaiSanPham.ShowDialog() == DialogResult.OK)
                {
                    loadLoaiSanPham();
                }
            }
        }

        //Nhà cung cấp
        void loadNhaCungCap()
        {
            SqlConnection connection = Global.GetConnection();
            string query = "SELECT * FROM NhaCungCap";

            SqlCommand command = new SqlCommand(query, connection);

            DataTable dataTable = new DataTable();

            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);

            dataAdapter.Fill(dataTable);

            connection.Close();

            dgrvNhaCungCap.DataSource = dataTable;
        }

        private void txbNhaCungCap_TextChanged(object sender, EventArgs e)
        {
            string searchText = txbNhaCungCap.Text.Trim();

            if (searchText == "")
            {
                loadLoaiSanPham();
            }
            else
            {
                SqlConnection connection = Global.GetConnection();
                string query = "SELECT * FROM NhaCungCap WHERE TenNCC like '%" + searchText + "%'";
                SqlCommand command = new SqlCommand(query, connection);
                DataTable dataTable = new DataTable();
                SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                dataAdapter.Fill(dataTable);
                connection.Close();
                dgrvNhaCungCap.DataSource = dataTable;
            }
        }

        private void iconPictureClearNhaCungCap_Click(object sender, EventArgs e)
        {
            txbNhaCungCap.Clear();
        }

        private void iconPictureNhaCungCap_Click(object sender, EventArgs e)
        {
            FormNhaCungCap formNhaCungCap = new FormNhaCungCap();
            if (formNhaCungCap.ShowDialog() == DialogResult.OK)
            {
                loadNhaCungCap();
            }
        }

        private void dgrvNhaCungCap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvNhaCungCap.Rows[e.RowIndex].Cells["MaNCC"].Value != null)
            {
                DataGridViewRow row = dgrvNhaCungCap.Rows[e.RowIndex];

                int MaNCC = Convert.ToInt32(row.Cells["MaNCC"].Value);
                string tenNCC = row.Cells["TenNCC"].Value.ToString();
                string diaChi = row.Cells["DiaChi"].Value.ToString();
                string SDT = row.Cells["SDT"].Value.ToString();

                FormUpdateNcc formUpdateNcc = new FormUpdateNcc(MaNCC);
                if (formUpdateNcc.ShowDialog() == DialogResult.OK)
                {
                    loadNhaCungCap();
                }
            }
        }

        //Hoa don
        void loadHoaDon()
        {
            SqlConnection connection = Global.GetConnection();
            string query = "SELECT * FROM HoaDon";
            SqlCommand command = new SqlCommand(query, connection);
            DataTable dataTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
            dataAdapter.Fill(dataTable);
            connection.Close();
            dgrvHoaDonAdmin.DataSource = dataTable;
        }

        private void dgrvHoaDonAdmin_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgrvHoaDonAdmin.Rows[e.RowIndex].Cells["MaHD"].Value != null)
            {
                DataGridViewRow row = dgrvHoaDonAdmin.Rows[e.RowIndex];

                int MaHD = Convert.ToInt32(row.Cells["MaHD"].Value);

                FormDetailHoaDon formDetailHoaDon = new FormDetailHoaDon(MaHD);
                formDetailHoaDon.Show();
            }
        }
    }
}
