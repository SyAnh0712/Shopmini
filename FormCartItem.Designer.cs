namespace Shopmini
{
    partial class FormCartItem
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
            this.groupBoxGhiChuCart = new System.Windows.Forms.GroupBox();
            this.lblGhiChuCart = new System.Windows.Forms.Label();
            this.lblTenSpCartItem = new System.Windows.Forms.Label();
            this.pictureBoxCartItem = new System.Windows.Forms.PictureBox();
            this.lblSoLuongCartItem = new System.Windows.Forms.Label();
            this.lblSoLuongTextCartItem = new System.Windows.Forms.Label();
            this.lblDonViCartItem = new System.Windows.Forms.Label();
            this.LblGiaCartItem = new System.Windows.Forms.Label();
            this.groupBoxGhiChuCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCartItem)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxGhiChuCart
            // 
            this.groupBoxGhiChuCart.Controls.Add(this.lblGhiChuCart);
            this.groupBoxGhiChuCart.Location = new System.Drawing.Point(172, 29);
            this.groupBoxGhiChuCart.Name = "groupBoxGhiChuCart";
            this.groupBoxGhiChuCart.Size = new System.Drawing.Size(385, 77);
            this.groupBoxGhiChuCart.TabIndex = 13;
            this.groupBoxGhiChuCart.TabStop = false;
            this.groupBoxGhiChuCart.Text = "Ghi chú";
            // 
            // lblGhiChuCart
            // 
            this.lblGhiChuCart.Location = new System.Drawing.Point(7, 20);
            this.lblGhiChuCart.Name = "lblGhiChuCart";
            this.lblGhiChuCart.Size = new System.Drawing.Size(372, 54);
            this.lblGhiChuCart.TabIndex = 0;
            this.lblGhiChuCart.Click += new System.EventHandler(this.lblGhiChuCart_Click);
            // 
            // lblTenSpCartItem
            // 
            this.lblTenSpCartItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSpCartItem.Location = new System.Drawing.Point(168, 2);
            this.lblTenSpCartItem.Name = "lblTenSpCartItem";
            this.lblTenSpCartItem.Size = new System.Drawing.Size(389, 23);
            this.lblTenSpCartItem.TabIndex = 8;
            this.lblTenSpCartItem.Text = "a";
            this.lblTenSpCartItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBoxCartItem
            // 
            this.pictureBoxCartItem.Location = new System.Drawing.Point(9, 2);
            this.pictureBoxCartItem.Name = "pictureBoxCartItem";
            this.pictureBoxCartItem.Size = new System.Drawing.Size(153, 104);
            this.pictureBoxCartItem.TabIndex = 7;
            this.pictureBoxCartItem.TabStop = false;
            // 
            // lblSoLuongCartItem
            // 
            this.lblSoLuongCartItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuongCartItem.Location = new System.Drawing.Point(666, 66);
            this.lblSoLuongCartItem.Name = "lblSoLuongCartItem";
            this.lblSoLuongCartItem.Size = new System.Drawing.Size(99, 23);
            this.lblSoLuongCartItem.TabIndex = 12;
            this.lblSoLuongCartItem.Text = "1";
            this.lblSoLuongCartItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSoLuongTextCartItem
            // 
            this.lblSoLuongTextCartItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuongTextCartItem.Location = new System.Drawing.Point(575, 66);
            this.lblSoLuongTextCartItem.Name = "lblSoLuongTextCartItem";
            this.lblSoLuongTextCartItem.Size = new System.Drawing.Size(85, 23);
            this.lblSoLuongTextCartItem.TabIndex = 11;
            this.lblSoLuongTextCartItem.Text = "Số lượng:";
            this.lblSoLuongTextCartItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDonViCartItem
            // 
            this.lblDonViCartItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDonViCartItem.Location = new System.Drawing.Point(762, 11);
            this.lblDonViCartItem.Name = "lblDonViCartItem";
            this.lblDonViCartItem.Size = new System.Drawing.Size(19, 23);
            this.lblDonViCartItem.TabIndex = 10;
            this.lblDonViCartItem.Text = "đ";
            this.lblDonViCartItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblGiaCartItem
            // 
            this.LblGiaCartItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblGiaCartItem.Location = new System.Drawing.Point(563, 11);
            this.LblGiaCartItem.Name = "LblGiaCartItem";
            this.LblGiaCartItem.Size = new System.Drawing.Size(202, 23);
            this.LblGiaCartItem.TabIndex = 9;
            this.LblGiaCartItem.Text = "1";
            this.LblGiaCartItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FormCartItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.groupBoxGhiChuCart);
            this.Controls.Add(this.lblTenSpCartItem);
            this.Controls.Add(this.pictureBoxCartItem);
            this.Controls.Add(this.lblSoLuongCartItem);
            this.Controls.Add(this.lblSoLuongTextCartItem);
            this.Controls.Add(this.lblDonViCartItem);
            this.Controls.Add(this.LblGiaCartItem);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "FormCartItem";
            this.Size = new System.Drawing.Size(791, 109);
            this.Load += new System.EventHandler(this.FormCartItem_Load);
            this.Click += new System.EventHandler(this.FormCartItem_Click);
            this.groupBoxGhiChuCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCartItem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxGhiChuCart;
        private System.Windows.Forms.Label lblGhiChuCart;
        private System.Windows.Forms.Label lblTenSpCartItem;
        private System.Windows.Forms.PictureBox pictureBoxCartItem;
        private System.Windows.Forms.Label lblSoLuongCartItem;
        private System.Windows.Forms.Label lblSoLuongTextCartItem;
        private System.Windows.Forms.Label lblDonViCartItem;
        private System.Windows.Forms.Label LblGiaCartItem;
    }
}
