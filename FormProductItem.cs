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
using System.Net;
using System.Net.Http;


namespace Shopmini
{
    public partial class FormProductItem : UserControl
    {
        public int maND { get; set; }
        public FormProductItem()
        {
            InitializeComponent();
        }

        private void FormProductItem_Load(object sender, EventArgs e)
        {

        }

        private SanPham sanPhamHienTai;
        public async Task SetProduct(SanPham sp , int MaND)
        {
            sanPhamHienTai = sp;
            this.maND = MaND;
            lblTenProductItem.Text = sp.Ten;
            lblSoTienProductItem.Text = sp.Gia.ToString();
            lblSoLuongSanCoProductItem.Text = sp.SoLuong.ToString();
            if (!string.IsNullOrEmpty(sp.HinhAnh))
            {
                try
                {
                    if (sp.HinhAnh.StartsWith("http"))
                    {
                        using (HttpClient client = new HttpClient())
                        {
                            var data = await client.GetByteArrayAsync(sp.HinhAnh);
                            using (var ms = new MemoryStream(data))
                            {
                                pictureBoxProductItem.Image = Image.FromStream(ms);
                                pictureBoxProductItem.SizeMode = PictureBoxSizeMode.StretchImage;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    string bug = ex.Message;
                }
            }
            this.Click += FormProductItem_Click;
            foreach (Control c in this.Controls)
            {
                c.Click += FormProductItem_Click;
            }
        }

        private void FormProductItem_Click(object sender, EventArgs e)
        {
            if (sanPhamHienTai != null)
            {
    
                DetailProduct form = new DetailProduct(sanPhamHienTai , maND);
                form.Show();
            }
            else
            {
                MessageBox.Show("Chưa có sản phẩm nào");
            }
        }

    }
}