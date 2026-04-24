namespace Shopmini
{
    partial class FormDetailCart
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelDetailCart = new System.Windows.Forms.Panel();
            this.grbGhiChuDetailCart = new System.Windows.Forms.GroupBox();
            this.txbGhiChuDetailCart = new System.Windows.Forms.TextBox();
            this.lblTenSanPhamDetailCart = new System.Windows.Forms.Label();
            this.ptbDetailCart = new System.Windows.Forms.PictureBox();
            this.lblGiaTextDetailCart = new System.Windows.Forms.Label();
            this.lblDonViDetailCart = new System.Windows.Forms.Label();
            this.lblSoLuongDetailCart = new System.Windows.Forms.Label();
            this.iconButtonTangDetailCart = new FontAwesome.Sharp.IconButton();
            this.lblGiaDetailCart = new System.Windows.Forms.Label();
            this.iconButtonGiamDetailCart = new FontAwesome.Sharp.IconButton();
            this.btnXoaCart = new System.Windows.Forms.Button();
            this.btnSuaCart = new System.Windows.Forms.Button();
            this.panelDetailCart.SuspendLayout();
            this.grbGhiChuDetailCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbDetailCart)).BeginInit();
            this.SuspendLayout();
            // 
            // panelDetailCart
            // 
            this.panelDetailCart.Controls.Add(this.btnSuaCart);
            this.panelDetailCart.Controls.Add(this.btnXoaCart);
            this.panelDetailCart.Controls.Add(this.grbGhiChuDetailCart);
            this.panelDetailCart.Controls.Add(this.lblTenSanPhamDetailCart);
            this.panelDetailCart.Controls.Add(this.ptbDetailCart);
            this.panelDetailCart.Controls.Add(this.lblGiaTextDetailCart);
            this.panelDetailCart.Controls.Add(this.lblDonViDetailCart);
            this.panelDetailCart.Controls.Add(this.lblSoLuongDetailCart);
            this.panelDetailCart.Controls.Add(this.iconButtonTangDetailCart);
            this.panelDetailCart.Controls.Add(this.lblGiaDetailCart);
            this.panelDetailCart.Controls.Add(this.iconButtonGiamDetailCart);
            this.panelDetailCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetailCart.Location = new System.Drawing.Point(0, 0);
            this.panelDetailCart.Name = "panelDetailCart";
            this.panelDetailCart.Size = new System.Drawing.Size(760, 397);
            this.panelDetailCart.TabIndex = 0;
            // 
            // grbGhiChuDetailCart
            // 
            this.grbGhiChuDetailCart.Controls.Add(this.txbGhiChuDetailCart);
            this.grbGhiChuDetailCart.Location = new System.Drawing.Point(412, 105);
            this.grbGhiChuDetailCart.Name = "grbGhiChuDetailCart";
            this.grbGhiChuDetailCart.Size = new System.Drawing.Size(338, 163);
            this.grbGhiChuDetailCart.TabIndex = 11;
            this.grbGhiChuDetailCart.TabStop = false;
            this.grbGhiChuDetailCart.Text = "Ghi chú yêu cầu cho Shop";
            // 
            // txbGhiChuDetailCart
            // 
            this.txbGhiChuDetailCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txbGhiChuDetailCart.Location = new System.Drawing.Point(3, 16);
            this.txbGhiChuDetailCart.Multiline = true;
            this.txbGhiChuDetailCart.Name = "txbGhiChuDetailCart";
            this.txbGhiChuDetailCart.Size = new System.Drawing.Size(332, 144);
            this.txbGhiChuDetailCart.TabIndex = 0;
            // 
            // lblTenSanPhamDetailCart
            // 
            this.lblTenSanPhamDetailCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSanPhamDetailCart.Location = new System.Drawing.Point(408, 17);
            this.lblTenSanPhamDetailCart.Name = "lblTenSanPhamDetailCart";
            this.lblTenSanPhamDetailCart.Size = new System.Drawing.Size(342, 35);
            this.lblTenSanPhamDetailCart.TabIndex = 9;
            this.lblTenSanPhamDetailCart.Text = "Áo giữ nhiệt";
            this.lblTenSanPhamDetailCart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ptbDetailCart
            // 
            this.ptbDetailCart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ptbDetailCart.Location = new System.Drawing.Point(10, 17);
            this.ptbDetailCart.Name = "ptbDetailCart";
            this.ptbDetailCart.Size = new System.Drawing.Size(390, 363);
            this.ptbDetailCart.TabIndex = 8;
            this.ptbDetailCart.TabStop = false;
            // 
            // lblGiaTextDetailCart
            // 
            this.lblGiaTextDetailCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTextDetailCart.Location = new System.Drawing.Point(411, 300);
            this.lblGiaTextDetailCart.Name = "lblGiaTextDetailCart";
            this.lblGiaTextDetailCart.Size = new System.Drawing.Size(47, 35);
            this.lblGiaTextDetailCart.TabIndex = 16;
            this.lblGiaTextDetailCart.Text = "Giá:";
            this.lblGiaTextDetailCart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDonViDetailCart
            // 
            this.lblDonViDetailCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonViDetailCart.Location = new System.Drawing.Point(628, 300);
            this.lblDonViDetailCart.Name = "lblDonViDetailCart";
            this.lblDonViDetailCart.Size = new System.Drawing.Size(22, 35);
            this.lblDonViDetailCart.TabIndex = 15;
            this.lblDonViDetailCart.Text = "đ";
            this.lblDonViDetailCart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSoLuongDetailCart
            // 
            this.lblSoLuongDetailCart.AutoSize = true;
            this.lblSoLuongDetailCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuongDetailCart.Location = new System.Drawing.Point(699, 308);
            this.lblSoLuongDetailCart.Name = "lblSoLuongDetailCart";
            this.lblSoLuongDetailCart.Size = new System.Drawing.Size(18, 20);
            this.lblSoLuongDetailCart.TabIndex = 13;
            this.lblSoLuongDetailCart.Text = "1";
            // 
            // iconButtonTangDetailCart
            // 
            this.iconButtonTangDetailCart.BackColor = System.Drawing.SystemColors.Control;
            this.iconButtonTangDetailCart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.iconButtonTangDetailCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonTangDetailCart.IconChar = FontAwesome.Sharp.IconChar.PlusCircle;
            this.iconButtonTangDetailCart.IconColor = System.Drawing.Color.Black;
            this.iconButtonTangDetailCart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonTangDetailCart.IconSize = 20;
            this.iconButtonTangDetailCart.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconButtonTangDetailCart.Location = new System.Drawing.Point(720, 306);
            this.iconButtonTangDetailCart.Margin = new System.Windows.Forms.Padding(0);
            this.iconButtonTangDetailCart.Name = "iconButtonTangDetailCart";
            this.iconButtonTangDetailCart.Size = new System.Drawing.Size(28, 26);
            this.iconButtonTangDetailCart.TabIndex = 12;
            this.iconButtonTangDetailCart.UseVisualStyleBackColor = false;
            this.iconButtonTangDetailCart.Click += new System.EventHandler(this.iconButtonTangDetailCart_Click);
            // 
            // lblGiaDetailCart
            // 
            this.lblGiaDetailCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaDetailCart.Location = new System.Drawing.Point(452, 300);
            this.lblGiaDetailCart.Name = "lblGiaDetailCart";
            this.lblGiaDetailCart.Size = new System.Drawing.Size(181, 35);
            this.lblGiaDetailCart.TabIndex = 14;
            this.lblGiaDetailCart.Text = "18000";
            this.lblGiaDetailCart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // iconButtonGiamDetailCart
            // 
            this.iconButtonGiamDetailCart.BackColor = System.Drawing.SystemColors.Control;
            this.iconButtonGiamDetailCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonGiamDetailCart.IconChar = FontAwesome.Sharp.IconChar.Minus;
            this.iconButtonGiamDetailCart.IconColor = System.Drawing.Color.Black;
            this.iconButtonGiamDetailCart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonGiamDetailCart.IconSize = 20;
            this.iconButtonGiamDetailCart.Location = new System.Drawing.Point(668, 306);
            this.iconButtonGiamDetailCart.Name = "iconButtonGiamDetailCart";
            this.iconButtonGiamDetailCart.Size = new System.Drawing.Size(28, 26);
            this.iconButtonGiamDetailCart.TabIndex = 10;
            this.iconButtonGiamDetailCart.UseVisualStyleBackColor = false;
            this.iconButtonGiamDetailCart.Click += new System.EventHandler(this.iconButtonGiamDetailCart_Click);
            // 
            // btnXoaCart
            // 
            this.btnXoaCart.Location = new System.Drawing.Point(672, 357);
            this.btnXoaCart.Name = "btnXoaCart";
            this.btnXoaCart.Size = new System.Drawing.Size(75, 23);
            this.btnXoaCart.TabIndex = 17;
            this.btnXoaCart.Text = "Xóa";
            this.btnXoaCart.UseVisualStyleBackColor = true;
            this.btnXoaCart.Click += new System.EventHandler(this.btnXoaCart_Click);
            // 
            // btnSuaCart
            // 
            this.btnSuaCart.Location = new System.Drawing.Point(575, 357);
            this.btnSuaCart.Name = "btnSuaCart";
            this.btnSuaCart.Size = new System.Drawing.Size(75, 23);
            this.btnSuaCart.TabIndex = 18;
            this.btnSuaCart.Text = "Sửa";
            this.btnSuaCart.UseVisualStyleBackColor = true;
            this.btnSuaCart.Click += new System.EventHandler(this.btnSuaCart_Click);
            // 
            // FormDetailCart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 397);
            this.Controls.Add(this.panelDetailCart);
            this.Name = "FormDetailCart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDetailCart";
            this.Load += new System.EventHandler(this.FormDetailCart_Load);
            this.panelDetailCart.ResumeLayout(false);
            this.panelDetailCart.PerformLayout();
            this.grbGhiChuDetailCart.ResumeLayout(false);
            this.grbGhiChuDetailCart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbDetailCart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDetailCart;
        private System.Windows.Forms.Button btnSuaCart;
        private System.Windows.Forms.Button btnXoaCart;
        private System.Windows.Forms.GroupBox grbGhiChuDetailCart;
        private System.Windows.Forms.TextBox txbGhiChuDetailCart;
        private System.Windows.Forms.Label lblTenSanPhamDetailCart;
        private System.Windows.Forms.PictureBox ptbDetailCart;
        private System.Windows.Forms.Label lblGiaTextDetailCart;
        private System.Windows.Forms.Label lblDonViDetailCart;
        private System.Windows.Forms.Label lblSoLuongDetailCart;
        private FontAwesome.Sharp.IconButton iconButtonTangDetailCart;
        private System.Windows.Forms.Label lblGiaDetailCart;
        private FontAwesome.Sharp.IconButton iconButtonGiamDetailCart;
    }
}