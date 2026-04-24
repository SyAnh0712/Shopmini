namespace Shopmini
{
    partial class FormGioHang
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
            this.panelGioHang = new System.Windows.Forms.Panel();
            this.flowLayoutPanelCart = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTopCart = new System.Windows.Forms.Panel();
            this.lblLogoCart = new System.Windows.Forms.Label();
            this.panelBottomCart = new System.Windows.Forms.Panel();
            this.lblDonViCart = new System.Windows.Forms.Label();
            this.lblTongTienCart = new System.Windows.Forms.Label();
            this.lblTongTienTextCart = new System.Windows.Forms.Label();
            this.btnThanhToanCart = new System.Windows.Forms.Button();
            this.iconPictureBoxLoadCart = new FontAwesome.Sharp.IconPictureBox();
            this.panelGioHang.SuspendLayout();
            this.panelTopCart.SuspendLayout();
            this.panelBottomCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBoxLoadCart)).BeginInit();
            this.SuspendLayout();
            // 
            // panelGioHang
            // 
            this.panelGioHang.Controls.Add(this.flowLayoutPanelCart);
            this.panelGioHang.Controls.Add(this.panelTopCart);
            this.panelGioHang.Controls.Add(this.panelBottomCart);
            this.panelGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGioHang.Location = new System.Drawing.Point(0, 0);
            this.panelGioHang.Name = "panelGioHang";
            this.panelGioHang.Size = new System.Drawing.Size(794, 560);
            this.panelGioHang.TabIndex = 0;
            // 
            // flowLayoutPanelCart
            // 
            this.flowLayoutPanelCart.AutoScroll = true;
            this.flowLayoutPanelCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelCart.Location = new System.Drawing.Point(0, 67);
            this.flowLayoutPanelCart.Name = "flowLayoutPanelCart";
            this.flowLayoutPanelCart.Size = new System.Drawing.Size(794, 440);
            this.flowLayoutPanelCart.TabIndex = 3;
            // 
            // panelTopCart
            // 
            this.panelTopCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(234)))), ((int)(((byte)(253)))));
            this.panelTopCart.Controls.Add(this.iconPictureBoxLoadCart);
            this.panelTopCart.Controls.Add(this.lblLogoCart);
            this.panelTopCart.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopCart.Location = new System.Drawing.Point(0, 0);
            this.panelTopCart.Name = "panelTopCart";
            this.panelTopCart.Size = new System.Drawing.Size(794, 67);
            this.panelTopCart.TabIndex = 2;
            // 
            // lblLogoCart
            // 
            this.lblLogoCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogoCart.Location = new System.Drawing.Point(239, 9);
            this.lblLogoCart.Name = "lblLogoCart";
            this.lblLogoCart.Size = new System.Drawing.Size(328, 55);
            this.lblLogoCart.TabIndex = 0;
            this.lblLogoCart.Text = "Giỏ hàng của tôi ";
            this.lblLogoCart.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelBottomCart
            // 
            this.panelBottomCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(234)))), ((int)(((byte)(253)))));
            this.panelBottomCart.Controls.Add(this.lblDonViCart);
            this.panelBottomCart.Controls.Add(this.lblTongTienCart);
            this.panelBottomCart.Controls.Add(this.lblTongTienTextCart);
            this.panelBottomCart.Controls.Add(this.btnThanhToanCart);
            this.panelBottomCart.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottomCart.Location = new System.Drawing.Point(0, 507);
            this.panelBottomCart.Name = "panelBottomCart";
            this.panelBottomCart.Size = new System.Drawing.Size(794, 53);
            this.panelBottomCart.TabIndex = 1;
            // 
            // lblDonViCart
            // 
            this.lblDonViCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonViCart.Location = new System.Drawing.Point(628, 9);
            this.lblDonViCart.Name = "lblDonViCart";
            this.lblDonViCart.Size = new System.Drawing.Size(15, 32);
            this.lblDonViCart.TabIndex = 3;
            this.lblDonViCart.Text = "đ";
            this.lblDonViCart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTongTienCart
            // 
            this.lblTongTienCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTienCart.Location = new System.Drawing.Point(123, 9);
            this.lblTongTienCart.Name = "lblTongTienCart";
            this.lblTongTienCart.Size = new System.Drawing.Size(507, 32);
            this.lblTongTienCart.TabIndex = 2;
            this.lblTongTienCart.Text = "0";
            this.lblTongTienCart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTongTienTextCart
            // 
            this.lblTongTienTextCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTienTextCart.Location = new System.Drawing.Point(12, 9);
            this.lblTongTienTextCart.Name = "lblTongTienTextCart";
            this.lblTongTienTextCart.Size = new System.Drawing.Size(105, 32);
            this.lblTongTienTextCart.TabIndex = 1;
            this.lblTongTienTextCart.Text = "Tổng tiền:";
            this.lblTongTienTextCart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnThanhToanCart
            // 
            this.btnThanhToanCart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThanhToanCart.Location = new System.Drawing.Point(677, 9);
            this.btnThanhToanCart.Name = "btnThanhToanCart";
            this.btnThanhToanCart.Size = new System.Drawing.Size(105, 32);
            this.btnThanhToanCart.TabIndex = 0;
            this.btnThanhToanCart.Text = "Thanh toán";
            this.btnThanhToanCart.UseVisualStyleBackColor = true;
            this.btnThanhToanCart.Click += new System.EventHandler(this.btnThanhToanCart_Click);
            // 
            // iconPictureBoxLoadCart
            // 
            this.iconPictureBoxLoadCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(234)))), ((int)(((byte)(253)))));
            this.iconPictureBoxLoadCart.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconPictureBoxLoadCart.IconChar = FontAwesome.Sharp.IconChar.Rotate;
            this.iconPictureBoxLoadCart.IconColor = System.Drawing.SystemColors.ControlText;
            this.iconPictureBoxLoadCart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBoxLoadCart.Location = new System.Drawing.Point(759, 32);
            this.iconPictureBoxLoadCart.Name = "iconPictureBoxLoadCart";
            this.iconPictureBoxLoadCart.Size = new System.Drawing.Size(32, 32);
            this.iconPictureBoxLoadCart.TabIndex = 1;
            this.iconPictureBoxLoadCart.TabStop = false;
            this.iconPictureBoxLoadCart.Click += new System.EventHandler(this.iconPictureBoxLoadCart_Click);
            // 
            // FormGioHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(794, 560);
            this.Controls.Add(this.panelGioHang);
            this.Name = "FormGioHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giỏ hàng của tôi";
            this.Load += new System.EventHandler(this.FormGioHang_Load);
            this.panelGioHang.ResumeLayout(false);
            this.panelTopCart.ResumeLayout(false);
            this.panelBottomCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBoxLoadCart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelGioHang;
        private System.Windows.Forms.Panel panelBottomCart;
        private System.Windows.Forms.Panel panelTopCart;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCart;
        private System.Windows.Forms.Label lblLogoCart;
        private System.Windows.Forms.Button btnThanhToanCart;
        private System.Windows.Forms.Label lblDonViCart;
        private System.Windows.Forms.Label lblTongTienCart;
        private System.Windows.Forms.Label lblTongTienTextCart;
        private FontAwesome.Sharp.IconPictureBox iconPictureBoxLoadCart;
    }
}