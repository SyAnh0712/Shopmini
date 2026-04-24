namespace Shopmini
{
    partial class FormUpdateLoaiSanPham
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
            this.btnSuaLoaiSanPham = new System.Windows.Forms.Button();
            this.grbUpdateLoaiSanPham = new System.Windows.Forms.GroupBox();
            this.txbUpdateLoaiSanPham = new System.Windows.Forms.TextBox();
            this.btnXoaLoaiSanPham = new System.Windows.Forms.Button();
            this.grbUpdateLoaiSanPham.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSuaLoaiSanPham
            // 
            this.btnSuaLoaiSanPham.Location = new System.Drawing.Point(116, 77);
            this.btnSuaLoaiSanPham.Name = "btnSuaLoaiSanPham";
            this.btnSuaLoaiSanPham.Size = new System.Drawing.Size(75, 30);
            this.btnSuaLoaiSanPham.TabIndex = 3;
            this.btnSuaLoaiSanPham.Text = "Sửa";
            this.btnSuaLoaiSanPham.UseVisualStyleBackColor = true;
            this.btnSuaLoaiSanPham.Click += new System.EventHandler(this.btnSuaLoaiSanPham_Click);
            // 
            // grbUpdateLoaiSanPham
            // 
            this.grbUpdateLoaiSanPham.Controls.Add(this.txbUpdateLoaiSanPham);
            this.grbUpdateLoaiSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbUpdateLoaiSanPham.Location = new System.Drawing.Point(12, 10);
            this.grbUpdateLoaiSanPham.Name = "grbUpdateLoaiSanPham";
            this.grbUpdateLoaiSanPham.Size = new System.Drawing.Size(260, 61);
            this.grbUpdateLoaiSanPham.TabIndex = 2;
            this.grbUpdateLoaiSanPham.TabStop = false;
            this.grbUpdateLoaiSanPham.Text = "Tên loại sản phẩm:";
            // 
            // txbUpdateLoaiSanPham
            // 
            this.txbUpdateLoaiSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txbUpdateLoaiSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbUpdateLoaiSanPham.Location = new System.Drawing.Point(3, 18);
            this.txbUpdateLoaiSanPham.Name = "txbUpdateLoaiSanPham";
            this.txbUpdateLoaiSanPham.Size = new System.Drawing.Size(254, 29);
            this.txbUpdateLoaiSanPham.TabIndex = 0;
            // 
            // btnXoaLoaiSanPham
            // 
            this.btnXoaLoaiSanPham.Location = new System.Drawing.Point(197, 77);
            this.btnXoaLoaiSanPham.Name = "btnXoaLoaiSanPham";
            this.btnXoaLoaiSanPham.Size = new System.Drawing.Size(75, 30);
            this.btnXoaLoaiSanPham.TabIndex = 4;
            this.btnXoaLoaiSanPham.Text = "Xóa";
            this.btnXoaLoaiSanPham.UseVisualStyleBackColor = true;
            this.btnXoaLoaiSanPham.Click += new System.EventHandler(this.btnXoaLoaiSanPham_Click);
            // 
            // FormUpdateLoaiSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 117);
            this.Controls.Add(this.btnXoaLoaiSanPham);
            this.Controls.Add(this.btnSuaLoaiSanPham);
            this.Controls.Add(this.grbUpdateLoaiSanPham);
            this.Name = "FormUpdateLoaiSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi tiết loại sản phẩm";
            this.Load += new System.EventHandler(this.FormUpdateLoaiSanPham_Load);
            this.grbUpdateLoaiSanPham.ResumeLayout(false);
            this.grbUpdateLoaiSanPham.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSuaLoaiSanPham;
        private System.Windows.Forms.GroupBox grbUpdateLoaiSanPham;
        private System.Windows.Forms.TextBox txbUpdateLoaiSanPham;
        private System.Windows.Forms.Button btnXoaLoaiSanPham;
    }
}