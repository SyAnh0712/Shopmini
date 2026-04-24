namespace Shopmini
{
    partial class FormDetailHoaDon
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
            this.panelHoaDonAdmin = new System.Windows.Forms.Panel();
            this.dgrvDetailHoaDon = new System.Windows.Forms.DataGridView();
            this.panelHoaDonAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvDetailHoaDon)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHoaDonAdmin
            // 
            this.panelHoaDonAdmin.Controls.Add(this.dgrvDetailHoaDon);
            this.panelHoaDonAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHoaDonAdmin.Location = new System.Drawing.Point(0, 0);
            this.panelHoaDonAdmin.Name = "panelHoaDonAdmin";
            this.panelHoaDonAdmin.Size = new System.Drawing.Size(794, 642);
            this.panelHoaDonAdmin.TabIndex = 0;
            // 
            // dgrvDetailHoaDon
            // 
            this.dgrvDetailHoaDon.BackgroundColor = System.Drawing.Color.White;
            this.dgrvDetailHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrvDetailHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgrvDetailHoaDon.Location = new System.Drawing.Point(0, 0);
            this.dgrvDetailHoaDon.Name = "dgrvDetailHoaDon";
            this.dgrvDetailHoaDon.Size = new System.Drawing.Size(794, 642);
            this.dgrvDetailHoaDon.TabIndex = 0;
            // 
            // FormDetailHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(794, 642);
            this.Controls.Add(this.panelHoaDonAdmin);
            this.Name = "FormDetailHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi tiết hóa đơn";
            this.Load += new System.EventHandler(this.FormDetailHoaDon_Load);
            this.panelHoaDonAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgrvDetailHoaDon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHoaDonAdmin;
        private System.Windows.Forms.DataGridView dgrvDetailHoaDon;
    }
}