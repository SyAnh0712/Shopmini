namespace Shopmini
{
    partial class FormLoaiSanPham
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
            this.panelLoaiSanPham = new System.Windows.Forms.Panel();
            this.btnOkLoaiSanPham = new System.Windows.Forms.Button();
            this.grbLoaiSanPham = new System.Windows.Forms.GroupBox();
            this.txbLoaiSanPham = new System.Windows.Forms.TextBox();
            this.panelLoaiSanPham.SuspendLayout();
            this.grbLoaiSanPham.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLoaiSanPham
            // 
            this.panelLoaiSanPham.Controls.Add(this.btnOkLoaiSanPham);
            this.panelLoaiSanPham.Controls.Add(this.grbLoaiSanPham);
            this.panelLoaiSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLoaiSanPham.Location = new System.Drawing.Point(0, 0);
            this.panelLoaiSanPham.Name = "panelLoaiSanPham";
            this.panelLoaiSanPham.Size = new System.Drawing.Size(284, 117);
            this.panelLoaiSanPham.TabIndex = 0;
            // 
            // btnOkLoaiSanPham
            // 
            this.btnOkLoaiSanPham.Location = new System.Drawing.Point(197, 79);
            this.btnOkLoaiSanPham.Name = "btnOkLoaiSanPham";
            this.btnOkLoaiSanPham.Size = new System.Drawing.Size(75, 30);
            this.btnOkLoaiSanPham.TabIndex = 1;
            this.btnOkLoaiSanPham.Text = "Hoàn tất";
            this.btnOkLoaiSanPham.UseVisualStyleBackColor = true;
            this.btnOkLoaiSanPham.Click += new System.EventHandler(this.btnOkLoaiSanPham_Click);
            // 
            // grbLoaiSanPham
            // 
            this.grbLoaiSanPham.Controls.Add(this.txbLoaiSanPham);
            this.grbLoaiSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbLoaiSanPham.Location = new System.Drawing.Point(12, 12);
            this.grbLoaiSanPham.Name = "grbLoaiSanPham";
            this.grbLoaiSanPham.Size = new System.Drawing.Size(260, 61);
            this.grbLoaiSanPham.TabIndex = 0;
            this.grbLoaiSanPham.TabStop = false;
            this.grbLoaiSanPham.Text = "Tên loại sản phẩm mới:";
            // 
            // txbLoaiSanPham
            // 
            this.txbLoaiSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txbLoaiSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbLoaiSanPham.Location = new System.Drawing.Point(3, 18);
            this.txbLoaiSanPham.Name = "txbLoaiSanPham";
            this.txbLoaiSanPham.Size = new System.Drawing.Size(254, 29);
            this.txbLoaiSanPham.TabIndex = 0;
            // 
            // FormLoaiSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 117);
            this.Controls.Add(this.panelLoaiSanPham);
            this.Name = "FormLoaiSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loại sản phẩm";
            this.Load += new System.EventHandler(this.FormLoaiSanPham_Load);
            this.panelLoaiSanPham.ResumeLayout(false);
            this.grbLoaiSanPham.ResumeLayout(false);
            this.grbLoaiSanPham.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLoaiSanPham;
        private System.Windows.Forms.GroupBox grbLoaiSanPham;
        private System.Windows.Forms.TextBox txbLoaiSanPham;
        private System.Windows.Forms.Button btnOkLoaiSanPham;
    }
}