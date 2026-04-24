namespace Shopmini
{
    partial class FormUserManage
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
            this.tabHoaDonUser = new System.Windows.Forms.TabPage();
            this.dgrvHoaDonUser = new System.Windows.Forms.DataGridView();
            this.tabUser = new System.Windows.Forms.TabControl();
            this.tabHoaDonUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgrvHoaDonUser)).BeginInit();
            this.tabUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabHoaDonUser
            // 
            this.tabHoaDonUser.Controls.Add(this.dgrvHoaDonUser);
            this.tabHoaDonUser.Location = new System.Drawing.Point(4, 34);
            this.tabHoaDonUser.Name = "tabHoaDonUser";
            this.tabHoaDonUser.Padding = new System.Windows.Forms.Padding(3);
            this.tabHoaDonUser.Size = new System.Drawing.Size(802, 643);
            this.tabHoaDonUser.TabIndex = 0;
            this.tabHoaDonUser.Text = "Hóa đơn";
            this.tabHoaDonUser.UseVisualStyleBackColor = true;
            // 
            // dgrvHoaDonUser
            // 
            this.dgrvHoaDonUser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrvHoaDonUser.BackgroundColor = System.Drawing.Color.White;
            this.dgrvHoaDonUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrvHoaDonUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgrvHoaDonUser.Location = new System.Drawing.Point(3, 3);
            this.dgrvHoaDonUser.Name = "dgrvHoaDonUser";
            this.dgrvHoaDonUser.Size = new System.Drawing.Size(796, 637);
            this.dgrvHoaDonUser.TabIndex = 2;
            this.dgrvHoaDonUser.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgrvHoaDonUser_CellDoubleClick);
            // 
            // tabUser
            // 
            this.tabUser.Controls.Add(this.tabHoaDonUser);
            this.tabUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabUser.ItemSize = new System.Drawing.Size(60, 30);
            this.tabUser.Location = new System.Drawing.Point(0, 0);
            this.tabUser.Name = "tabUser";
            this.tabUser.SelectedIndex = 0;
            this.tabUser.Size = new System.Drawing.Size(810, 681);
            this.tabUser.TabIndex = 0;
            // 
            // FormUserManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabUser);
            this.Name = "FormUserManage";
            this.Size = new System.Drawing.Size(810, 681);
            this.Load += new System.EventHandler(this.FormUserManage_Load);
            this.tabHoaDonUser.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgrvHoaDonUser)).EndInit();
            this.tabUser.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabHoaDonUser;
        private System.Windows.Forms.TabControl tabUser;
        private System.Windows.Forms.DataGridView dgrvHoaDonUser;
    }
}
