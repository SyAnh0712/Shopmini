using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net.Http;

namespace Shopmini
{
    public partial class FormCartItem: UserControl
    {
        public FormCartItem()
        {
            InitializeComponent();
        }

        private void FormCartItem_Load(object sender, EventArgs e)
        {

        }

        private GioHang gioHangHienTai;
        public async Task SetCart(GioHang gh)
        {
            gioHangHienTai = gh;
            lblTenSpCartItem.Text = gh.TenSP;
            
            lblSoLuongCartItem.Text = gh.SoLuong.ToString();
            LblGiaCartItem.Text = (gh.DonGia).ToString();
            lblGhiChuCart.Text = gh.GhiChu;
            if (!string.IsNullOrEmpty(gh.HinhAnh))
            {
                try
                {
                    if (gh.HinhAnh.StartsWith("http"))
                    {
                        using (HttpClient client = new HttpClient())
                        {
                            var data = await client.GetByteArrayAsync(gh.HinhAnh);
                            using (var ms = new MemoryStream(data))
                            {
                                pictureBoxCartItem.Image = Image.FromStream(ms);
                                pictureBoxCartItem.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    string bug = ex.Message;
                }
            }
            this.Click += FormCartItem_Click;
            lblTenSpCartItem.Click += FormCartItem_Click;
            foreach (Control c in this.Controls)
            {
                c.Click += FormCartItem_Click;
            }
        }

        private void FormCartItem_Click(object sender, EventArgs e)
        {
            if (gioHangHienTai != null)
            {
                FormDetailCart form = new FormDetailCart(gioHangHienTai);
                form.Show();
            }
            else
            {
                MessageBox.Show("Không có sản phẩm nào trong giỏ hàng");
            }
        }

        private void lblGhiChuCart_Click(object sender, EventArgs e)
        {
            if (gioHangHienTai != null)
            {
                FormDetailCart form = new FormDetailCart(gioHangHienTai);
                form.Show();
            }
            else
            {
                MessageBox.Show("Không có sản phẩm nào trong giỏ hàng");
            }
        }
    }
}
