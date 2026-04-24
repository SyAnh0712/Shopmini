using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;


namespace Shopmini
{
    public partial class FormMain: Form
    {
        private IconButton currentBtn;
        private Panel leftBorderBtn;

        public int MaND { get; set; }
        public string HoTen { get; set; }
        public string Quyen { get; set; }
        public FormMain()
        {
            InitializeComponent();
            OpenHomeFormMain();
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 60);
            panelMenuFormMain.Controls.Add(leftBorderBtn);

        }
        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(172, 126, 241);
            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
        }

        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = Color.FromArgb(37, 36, 81);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBtn.ImageAlign = ContentAlignment.MiddleRight;

                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();

                iconptbCurrentFormMain.IconChar = currentBtn.IconChar;
                iconptbCurrentFormMain.IconColor = color;
                lblCurrentFormMain.Text = currentBtn.Text;
                lblCurrentFormMain.ForeColor = color;
            }
        }
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.FromArgb(106, 234, 253);
                currentBtn.ForeColor = Color.Black;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Color.Black;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            lblTenUserFormMain.Text = HoTen;
        }

        private void iconbtnTrangChuFormMain_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenHomeFormMain();
        }

        private void iconbtnSanPhamFormMain_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color2);
            panelLayoutFormMain.Controls.Clear();
            FormProduct formProduct = new FormProduct();
            formProduct.maND = MaND;
            formProduct.Dock = DockStyle.Fill;
            panelLayoutFormMain.Controls.Add(formProduct);
        }

        private void iconbtnThongKeFormMain_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color3);
            panelLayoutFormMain.Controls.Clear();
            FormStatistical formStatistical = new FormStatistical();
            formStatistical.Dock = DockStyle.Fill;
            panelLayoutFormMain.Controls.Add(formStatistical);
        }

        private void iconbtnQuanLyFormMain_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color4);
            if (Quyen == "Admin")
            {
                panelLayoutFormMain.Controls.Clear();
                FormAdminManage formAdminManage = new FormAdminManage();
                formAdminManage.Dock = DockStyle.Fill;
                panelLayoutFormMain.Controls.Add(formAdminManage);
            }
            else if (Quyen == "KhachHang")
            {
                panelLayoutFormMain.Controls.Clear();
                FormUserManage formUserManage = new FormUserManage(MaND);
                formUserManage.Dock = DockStyle.Fill;
                panelLayoutFormMain.Controls.Add(formUserManage);
            }
            else if (Quyen == "NhanVien")
            {
                panelLayoutFormMain.Controls.Clear();
                FormStaffManage formStaffManage = new FormStaffManage();
                formStaffManage.Dock = DockStyle.Fill;
                panelLayoutFormMain.Controls.Add(formStaffManage);
            }
        }

        private void iconbtnThietLapFormMain_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color5);
            ContextMenuStrip menu = new ContextMenuStrip();


            ToolStripMenuItem item1 = new ToolStripMenuItem("Đổi mật khẩu");
            item1.Size = new Size(200, 40); 
            item1.Click += DoiMatKhau_Click;
            menu.Items.Add(item1);


            ToolStripMenuItem item2 = new ToolStripMenuItem("Đăng xuất");
            item2.Size = new Size(200, 40);
            item2.Click += DangXuat_Click;
            menu.Items.Add(item2);

            ToolStripMenuItem item3 = new ToolStripMenuItem("Hỗ trợ");
            item3.Size = new Size(200, 40);
            item3.Click += HoTro_Click;
            menu.Items.Add(item3);


            Point location = new Point(0, -70);
            menu.Show(iconbtnThietLapFormMain, location);
        }
        private void DoiMatKhau_Click(object sender, EventArgs e)
        {
            FormDoiMatKhau formDoiMatKhau = new FormDoiMatKhau(MaND);
        
            formDoiMatKhau.Show();
        }

        private void DangXuat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đăng xuất thành công");
            this.Close();
        }

        private void HoTro_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hỗ trợ");
        }

        private void OpenHomeFormMain() 
        { 
            panelLayoutFormMain.Controls.Clear();
            FormHome formHome = new FormHome();
            formHome.Dock = DockStyle.Fill;
            panelLayoutFormMain.Controls.Add(formHome);
        }

        private void ptbLogoFormMain_Click(object sender, EventArgs e)
        {
            OpenHomeFormMain();
        }

        private void lblLogoLogin_Click(object sender, EventArgs e)
        {
            OpenHomeFormMain();
        }

        private void iconCartFormMain_Click(object sender, EventArgs e)
        {

            FormGioHang formGioHang = new FormGioHang();
            formGioHang.maND = MaND;
            formGioHang.Show();
        }
    }
}
