namespace Shopmini
{
    partial class FormProductItem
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
            this.lblTenProductItem = new System.Windows.Forms.Label();
            this.lblGiaProductItem = new System.Windows.Forms.Label();
            this.lblSoTienProductItem = new System.Windows.Forms.Label();
            this.lblDonViTienProductItem = new System.Windows.Forms.Label();
            this.lblSanCoProductItem = new System.Windows.Forms.Label();
            this.lblSoLuongSanCoProductItem = new System.Windows.Forms.Label();
            this.pictureBoxProductItem = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductItem)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTenProductItem
            // 
            this.lblTenProductItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenProductItem.Location = new System.Drawing.Point(21, 150);
            this.lblTenProductItem.Name = "lblTenProductItem";
            this.lblTenProductItem.Size = new System.Drawing.Size(214, 23);
            this.lblTenProductItem.TabIndex = 1;
            this.lblTenProductItem.Text = "Áo giữ nhiệt";
            this.lblTenProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblGiaProductItem
            // 
            this.lblGiaProductItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaProductItem.Location = new System.Drawing.Point(24, 177);
            this.lblGiaProductItem.Name = "lblGiaProductItem";
            this.lblGiaProductItem.Size = new System.Drawing.Size(40, 23);
            this.lblGiaProductItem.TabIndex = 2;
            this.lblGiaProductItem.Text = "Giá:";
            this.lblGiaProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblSoTienProductItem
            // 
            this.lblSoTienProductItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoTienProductItem.Location = new System.Drawing.Point(61, 177);
            this.lblSoTienProductItem.Name = "lblSoTienProductItem";
            this.lblSoTienProductItem.Size = new System.Drawing.Size(157, 23);
            this.lblSoTienProductItem.TabIndex = 3;
            this.lblSoTienProductItem.Text = "18,000";
            this.lblSoTienProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // lblDonViTienProductItem
            // 
            this.lblDonViTienProductItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonViTienProductItem.Location = new System.Drawing.Point(212, 177);
            this.lblDonViTienProductItem.Name = "lblDonViTienProductItem";
            this.lblDonViTienProductItem.Size = new System.Drawing.Size(23, 23);
            this.lblDonViTienProductItem.TabIndex = 4;
            this.lblDonViTienProductItem.Text = "đ";
            this.lblDonViTienProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSanCoProductItem
            // 
            this.lblSanCoProductItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSanCoProductItem.Location = new System.Drawing.Point(24, 200);
            this.lblSanCoProductItem.Name = "lblSanCoProductItem";
            this.lblSanCoProductItem.Size = new System.Drawing.Size(64, 23);
            this.lblSanCoProductItem.TabIndex = 5;
            this.lblSanCoProductItem.Text = "Sẵn có:";
            this.lblSanCoProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblSoLuongSanCoProductItem
            // 
            this.lblSoLuongSanCoProductItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuongSanCoProductItem.Location = new System.Drawing.Point(94, 200);
            this.lblSoLuongSanCoProductItem.Name = "lblSoLuongSanCoProductItem";
            this.lblSoLuongSanCoProductItem.Size = new System.Drawing.Size(137, 23);
            this.lblSoLuongSanCoProductItem.TabIndex = 6;
            this.lblSoLuongSanCoProductItem.Text = "188";
            this.lblSoLuongSanCoProductItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // pictureBoxProductItem
            // 
            this.pictureBoxProductItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBoxProductItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxProductItem.Location = new System.Drawing.Point(24, 13);
            this.pictureBoxProductItem.Name = "pictureBoxProductItem";
            this.pictureBoxProductItem.Size = new System.Drawing.Size(211, 134);
            this.pictureBoxProductItem.TabIndex = 0;
            this.pictureBoxProductItem.TabStop = false;

            // 
            // FormProductItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblSoLuongSanCoProductItem);
            this.Controls.Add(this.lblSanCoProductItem);
            this.Controls.Add(this.lblDonViTienProductItem);
            this.Controls.Add(this.lblSoTienProductItem);
            this.Controls.Add(this.lblGiaProductItem);
            this.Controls.Add(this.lblTenProductItem);
            this.Controls.Add(this.pictureBoxProductItem);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "FormProductItem";
            this.Size = new System.Drawing.Size(253, 233);
            this.Load += new System.EventHandler(this.FormProductItem_Load);
            this.Click += new System.EventHandler(this.FormProductItem_Click);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductItem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxProductItem;
        private System.Windows.Forms.Label lblTenProductItem;
        private System.Windows.Forms.Label lblGiaProductItem;
        private System.Windows.Forms.Label lblSoTienProductItem;
        private System.Windows.Forms.Label lblDonViTienProductItem;
        private System.Windows.Forms.Label lblSanCoProductItem;
        private System.Windows.Forms.Label lblSoLuongSanCoProductItem;
    }
}
