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

namespace Shopmini
{
    public partial class FormProduct : UserControl
    {
        private List<SanPham> danhSachSanPham;
        private int trangHienTai = 1;
        private int soSanPhamTrenTrang = 6;
        public int maND { get; set; }
        public FormProduct()
        {
            InitializeComponent();
        }

        public List<SanPham> LayDanhSachSanPham()
        {
            List<SanPham> danhSach = new List<SanPham>();

            using (SqlConnection connection = Global.GetConnection())
            {
                string query = "SELECT MaSP, TenSP, GiaBan, SoLuong, HinhAnh FROM SanPham";

                SqlCommand command = new SqlCommand(query, connection);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SanPham sp = new SanPham()
                        {
                            MaSP = reader.GetInt32(0),
                            Ten = reader.GetString(1),
                            Gia = reader.GetDecimal(2),
                            SoLuong = reader.GetInt32(3),
                            HinhAnh = reader.GetString(4)
                        };

                        danhSach.Add(sp);
                    }
                }
            }

            return danhSach;
        }

        private void FormProduct_Load(object sender, EventArgs e)
        {
            
            danhSachSanPham = LayDanhSachSanPham();
            HienThiTrang(trangHienTai);
            
        }

        private void HienThiTrang(int soTrang)
        {
            flowLayoutPanelFormProduct.Controls.Clear();
            int batDau = (soTrang - 1) * soSanPhamTrenTrang;
            var danhSachTrang = danhSachSanPham.Skip(batDau).Take(soSanPhamTrenTrang).ToList();

            foreach (var sp in danhSachTrang)
            {
                FormProductItem item = new FormProductItem();
                item.SetProduct(sp , maND);
                flowLayoutPanelFormProduct.Controls.Add(item);
            }
        }

        private void iconButtonBackFormProduct_Click(object sender, EventArgs e)
        {
            if (trangHienTai > 1)
            {
                trangHienTai--;
                HienThiTrang(trangHienTai);
                lblTrangHienTaiFormProduct.Text = trangHienTai.ToString();
            }
        }

        private void iconButtonNextFormProduct_Click(object sender, EventArgs e)
        {
            int tongTrang = (int)Math.Ceiling((double)danhSachSanPham.Count / soSanPhamTrenTrang);
            if (trangHienTai < tongTrang)
            {
                trangHienTai++;
                HienThiTrang(trangHienTai);
                lblTrangHienTaiFormProduct.Text = trangHienTai.ToString();
            }
        }

        private void txbTimKiemFormProduct_TextChanged(object sender, EventArgs e)
        {
            string searchText = txbTimKiemFormProduct.Text.Trim();

            TimKiemSanPham(searchText);
        }

        private void TimKiemSanPham(string tuKhoa)
        {
            flowLayoutPanelFormProduct.Controls.Clear();

            var ketQua = danhSachSanPham
                .Where(sp => sp.Ten.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            foreach (var sp in ketQua)
            {
                FormProductItem item = new FormProductItem();
                item.SetProduct(sp , maND);
                flowLayoutPanelFormProduct.Controls.Add(item);
            }
        }

        private void lblEx1FormProduct_Click(object sender, EventArgs e)
        {
            txbTimKiemFormProduct.Text = lblEx1FormProduct.Text;
        }

        private void lblEx2FormProduct_Click(object sender, EventArgs e)
        {
            txbTimKiemFormProduct.Text = lblEx2FormProduct.Text;
        }

        private void lblEx3FormProduct_Click(object sender, EventArgs e)
        {
            txbTimKiemFormProduct.Text = lblEx3FormProduct.Text;
        }

        private void lblEx4FormProduct_Click(object sender, EventArgs e)
        {
            txbTimKiemFormProduct.Text = lblEx4FormProduct.Text;
        }

        private void lblEx5FormProduct_Click(object sender, EventArgs e)
        {
            txbTimKiemFormProduct.Text = lblEx5FormProduct.Text;
        }

        private void iconClearCharFormProduct_Click(object sender, EventArgs e)
        {
            txbTimKiemFormProduct.Clear();
        }
    }
}
