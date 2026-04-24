namespace Shopmini
{
    partial class FormStaffManage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabStaff = new System.Windows.Forms.TabControl();
            this.tabTaiKhoanStaff = new System.Windows.Forms.TabPage();
            this.tabSanPhamStaff = new System.Windows.Forms.TabPage();
            this.tabHoaDonStaff = new System.Windows.Forms.TabPage();
            this.iconThemUserLoaiSanPham = new FontAwesome.Sharp.IconPictureBox();
            this.iconClearCharLoaiSanPham = new FontAwesome.Sharp.IconPictureBox();
            this.txbTimKiemTaiKhoan = new System.Windows.Forms.TextBox();
            this.dgrvAccountFormStaff = new System.Windows.Forms.DataGridView();
            this.iconAddSanPham = new FontAwesome.Sharp.IconPictureBox();
            this.iconClearCharSanPham = new FontAwesome.Sharp.IconPictureBox();
            this.txbTimKiemSanPham = new System.Windows.Forms.TextBox();
            this.dgrvSanPham = new System.Windows.Forms.DataGridView();
            this.dgrvHoaDonStaff = new System.Windows.Forms.DataGridView();
            this.tabStaff.SuspendLayout();
            this.tabTaiKhoanStaff.SuspendLayout();
            this.tabSanPhamStaff.SuspendLayout();
            this.tabHoaDonStaff.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconThemUserLoaiSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconClearCharLoaiSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvAccountFormStaff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconAddSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconClearCharSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvHoaDonStaff)).BeginInit();
            this.SuspendLayout();
            // 
            // tabStaff
            // 
            this.tabStaff.Controls.Add(this.tabTaiKhoanStaff);
            this.tabStaff.Controls.Add(this.tabSanPhamStaff);
            this.tabStaff.Controls.Add(this.tabHoaDonStaff);
            this.tabStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabStaff.ItemSize = new System.Drawing.Size(60, 30);
            this.tabStaff.Location = new System.Drawing.Point(0, 0);
            this.tabStaff.Name = "tabStaff";
            this.tabStaff.SelectedIndex = 0;
            this.tabStaff.Size = new System.Drawing.Size(810, 681);
            this.tabStaff.TabIndex = 0;
            // 
            // tabTaiKhoanStaff
            // 
            this.tabTaiKhoanStaff.BackColor = System.Drawing.Color.Aqua;
            this.tabTaiKhoanStaff.Controls.Add(this.iconThemUserLoaiSanPham);
            this.tabTaiKhoanStaff.Controls.Add(this.iconClearCharLoaiSanPham);
            this.tabTaiKhoanStaff.Controls.Add(this.txbTimKiemTaiKhoan);
            this.tabTaiKhoanStaff.Controls.Add(this.dgrvAccountFormStaff);
            this.tabTaiKhoanStaff.Location = new System.Drawing.Point(4, 34);
            this.tabTaiKhoanStaff.Name = "tabTaiKhoanStaff";
            this.tabTaiKhoanStaff.Padding = new System.Windows.Forms.Padding(3);
            this.tabTaiKhoanStaff.Size = new System.Drawing.Size(802, 643);
            this.tabTaiKhoanStaff.TabIndex = 0;
            this.tabTaiKhoanStaff.Text = "Tài khoản";
            // 
            // tabSanPhamStaff
            // 
            this.tabSanPhamStaff.BackColor = System.Drawing.Color.Aqua;
            this.tabSanPhamStaff.Controls.Add(this.iconAddSanPham);
            this.tabSanPhamStaff.Controls.Add(this.iconClearCharSanPham);
            this.tabSanPhamStaff.Controls.Add(this.txbTimKiemSanPham);
            this.tabSanPhamStaff.Controls.Add(this.dgrvSanPham);
            this.tabSanPhamStaff.Location = new System.Drawing.Point(4, 34);
            this.tabSanPhamStaff.Name = "tabSanPhamStaff";
            this.tabSanPhamStaff.Padding = new System.Windows.Forms.Padding(3);
            this.tabSanPhamStaff.Size = new System.Drawing.Size(802, 643);
            this.tabSanPhamStaff.TabIndex = 1;
            this.tabSanPhamStaff.Text = "Sản phẩm";
            // 
            // tabHoaDonStaff
            // 
            this.tabHoaDonStaff.Controls.Add(this.dgrvHoaDonStaff);
            this.tabHoaDonStaff.Location = new System.Drawing.Point(4, 34);
            this.tabHoaDonStaff.Name = "tabHoaDonStaff";
            this.tabHoaDonStaff.Padding = new System.Windows.Forms.Padding(3);
            this.tabHoaDonStaff.Size = new System.Drawing.Size(802, 643);
            this.tabHoaDonStaff.TabIndex = 2;
            this.tabHoaDonStaff.Text = "Hóa đơn";
            this.tabHoaDonStaff.UseVisualStyleBackColor = true;
            // 
            // iconThemUserLoaiSanPham
            // 
            this.iconThemUserLoaiSanPham.BackColor = System.Drawing.Color.Aqua;
            this.iconThemUserLoaiSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconThemUserLoaiSanPham.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconThemUserLoaiSanPham.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.iconThemUserLoaiSanPham.IconColor = System.Drawing.SystemColors.ControlText;
            this.iconThemUserLoaiSanPham.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconThemUserLoaiSanPham.IconSize = 28;
            this.iconThemUserLoaiSanPham.Location = new System.Drawing.Point(751, 42);
            this.iconThemUserLoaiSanPham.Name = "iconThemUserLoaiSanPham";
            this.iconThemUserLoaiSanPham.Size = new System.Drawing.Size(30, 28);
            this.iconThemUserLoaiSanPham.TabIndex = 15;
            this.iconThemUserLoaiSanPham.TabStop = false;
            this.iconThemUserLoaiSanPham.Click += new System.EventHandler(this.iconThemUserLoaiSanPham_Click);
            // 
            // iconClearCharLoaiSanPham
            // 
            this.iconClearCharLoaiSanPham.BackColor = System.Drawing.SystemColors.Window;
            this.iconClearCharLoaiSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconClearCharLoaiSanPham.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconClearCharLoaiSanPham.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.iconClearCharLoaiSanPham.IconColor = System.Drawing.SystemColors.ControlText;
            this.iconClearCharLoaiSanPham.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconClearCharLoaiSanPham.IconSize = 28;
            this.iconClearCharLoaiSanPham.Location = new System.Drawing.Point(661, 42);
            this.iconClearCharLoaiSanPham.Name = "iconClearCharLoaiSanPham";
            this.iconClearCharLoaiSanPham.Size = new System.Drawing.Size(30, 28);
            this.iconClearCharLoaiSanPham.TabIndex = 14;
            this.iconClearCharLoaiSanPham.TabStop = false;
            this.iconClearCharLoaiSanPham.Click += new System.EventHandler(this.iconClearCharLoaiSanPham_Click);
            // 
            // txbTimKiemTaiKhoan
            // 
            this.txbTimKiemTaiKhoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbTimKiemTaiKhoan.Location = new System.Drawing.Point(17, 37);
            this.txbTimKiemTaiKhoan.Name = "txbTimKiemTaiKhoan";
            this.txbTimKiemTaiKhoan.Size = new System.Drawing.Size(676, 35);
            this.txbTimKiemTaiKhoan.TabIndex = 13;
            this.txbTimKiemTaiKhoan.TextChanged += new System.EventHandler(this.txbTimKiemTaiKhoan_TextChanged);
            // 
            // dgrvAccountFormStaff
            // 
            this.dgrvAccountFormStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrvAccountFormStaff.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgrvAccountFormStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrvAccountFormStaff.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgrvAccountFormStaff.Location = new System.Drawing.Point(3, 170);
            this.dgrvAccountFormStaff.Name = "dgrvAccountFormStaff";
            this.dgrvAccountFormStaff.RowTemplate.Height = 40;
            this.dgrvAccountFormStaff.Size = new System.Drawing.Size(796, 470);
            this.dgrvAccountFormStaff.TabIndex = 12;
            this.dgrvAccountFormStaff.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrvAccountFormStaff_CellDoubleClick);
            // 
            // iconAddSanPham
            // 
            this.iconAddSanPham.BackColor = System.Drawing.Color.Aqua;
            this.iconAddSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconAddSanPham.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconAddSanPham.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            this.iconAddSanPham.IconColor = System.Drawing.SystemColors.ControlText;
            this.iconAddSanPham.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconAddSanPham.IconSize = 28;
            this.iconAddSanPham.Location = new System.Drawing.Point(751, 42);
            this.iconAddSanPham.Name = "iconAddSanPham";
            this.iconAddSanPham.Size = new System.Drawing.Size(30, 28);
            this.iconAddSanPham.TabIndex = 19;
            this.iconAddSanPham.TabStop = false;
            this.iconAddSanPham.Click += new System.EventHandler(this.iconAddSanPham_Click_1);
            // 
            // iconClearCharSanPham
            // 
            this.iconClearCharSanPham.BackColor = System.Drawing.SystemColors.Window;
            this.iconClearCharSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconClearCharSanPham.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconClearCharSanPham.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.iconClearCharSanPham.IconColor = System.Drawing.SystemColors.ControlText;
            this.iconClearCharSanPham.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconClearCharSanPham.IconSize = 28;
            this.iconClearCharSanPham.Location = new System.Drawing.Point(661, 42);
            this.iconClearCharSanPham.Name = "iconClearCharSanPham";
            this.iconClearCharSanPham.Size = new System.Drawing.Size(30, 28);
            this.iconClearCharSanPham.TabIndex = 18;
            this.iconClearCharSanPham.TabStop = false;
            this.iconClearCharSanPham.Click += new System.EventHandler(this.iconClearCharSanPham_Click_1);
            // 
            // txbTimKiemSanPham
            // 
            this.txbTimKiemSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbTimKiemSanPham.Location = new System.Drawing.Point(17, 37);
            this.txbTimKiemSanPham.Name = "txbTimKiemSanPham";
            this.txbTimKiemSanPham.Size = new System.Drawing.Size(676, 35);
            this.txbTimKiemSanPham.TabIndex = 17;
            this.txbTimKiemSanPham.TextChanged += new System.EventHandler(this.txbTimKiemSanPham_TextChanged_1);
            // 
            // dgrvSanPham
            // 
            this.dgrvSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrvSanPham.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgrvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrvSanPham.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgrvSanPham.Location = new System.Drawing.Point(3, 170);
            this.dgrvSanPham.Name = "dgrvSanPham";
            this.dgrvSanPham.RowTemplate.Height = 40;
            this.dgrvSanPham.Size = new System.Drawing.Size(796, 470);
            this.dgrvSanPham.TabIndex = 16;
            this.dgrvSanPham.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrvSanPham_CellDoubleClick_1);
            // 
            // dgrvHoaDonStaff
            // 
            this.dgrvHoaDonStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrvHoaDonStaff.BackgroundColor = System.Drawing.Color.White;
            this.dgrvHoaDonStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrvHoaDonStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgrvHoaDonStaff.Location = new System.Drawing.Point(3, 3);
            this.dgrvHoaDonStaff.Name = "dgrvHoaDonStaff";
            this.dgrvHoaDonStaff.Size = new System.Drawing.Size(796, 637);
            this.dgrvHoaDonStaff.TabIndex = 1;
            this.dgrvHoaDonStaff.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrvHoaDonStaff_CellDoubleClick);
            // 
            // FormStaffManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabStaff);
            this.Name = "FormStaffManage";
            this.Size = new System.Drawing.Size(810, 681);
            this.Load += new System.EventHandler(this.FormStaffManage_Load);
            this.tabStaff.ResumeLayout(false);
            this.tabTaiKhoanStaff.ResumeLayout(false);
            this.tabTaiKhoanStaff.PerformLayout();
            this.tabSanPhamStaff.ResumeLayout(false);
            this.tabSanPhamStaff.PerformLayout();
            this.tabHoaDonStaff.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconThemUserLoaiSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconClearCharLoaiSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvAccountFormStaff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconAddSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconClearCharSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvHoaDonStaff)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabStaff;
        private System.Windows.Forms.TabPage tabTaiKhoanStaff;
        private System.Windows.Forms.TabPage tabSanPhamStaff;
        private System.Windows.Forms.TabPage tabHoaDonStaff;
        private FontAwesome.Sharp.IconPictureBox iconThemUserLoaiSanPham;
        private FontAwesome.Sharp.IconPictureBox iconClearCharLoaiSanPham;
        private System.Windows.Forms.TextBox txbTimKiemTaiKhoan;
        private System.Windows.Forms.DataGridView dgrvAccountFormStaff;
        private FontAwesome.Sharp.IconPictureBox iconAddSanPham;
        private FontAwesome.Sharp.IconPictureBox iconClearCharSanPham;
        private System.Windows.Forms.TextBox txbTimKiemSanPham;
        private System.Windows.Forms.DataGridView dgrvSanPham;
        private System.Windows.Forms.DataGridView dgrvHoaDonStaff;
    }
}
