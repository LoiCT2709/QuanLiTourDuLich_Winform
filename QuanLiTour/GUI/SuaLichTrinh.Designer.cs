namespace GUI
{
    partial class SuaLichTrinh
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
            this.txbGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.cbTrangThai = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txbMaChiTietDonDat = new System.Windows.Forms.TextBox();
            this.txbSoTienThanhToan = new System.Windows.Forms.TextBox();
            this.txbMaSoLichTrinh = new System.Windows.Forms.TextBox();
            this.lblSoTienThanhToan = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblMaChiTietDonDat = new System.Windows.Forms.Label();
            this.lblMaSoLichTrinh = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txbGhiChu
            // 
            this.txbGhiChu.Location = new System.Drawing.Point(159, 207);
            this.txbGhiChu.Multiline = true;
            this.txbGhiChu.Name = "txbGhiChu";
            this.txbGhiChu.Size = new System.Drawing.Size(300, 165);
            this.txbGhiChu.TabIndex = 51;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(23, 207);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(51, 16);
            this.lblGhiChu.TabIndex = 50;
            this.lblGhiChu.Text = "Ghi chú";
            // 
            // cbTrangThai
            // 
            this.cbTrangThai.FormattingEnabled = true;
            this.cbTrangThai.Location = new System.Drawing.Point(159, 117);
            this.cbTrangThai.Name = "cbTrangThai";
            this.cbTrangThai.Size = new System.Drawing.Size(122, 24);
            this.cbTrangThai.TabIndex = 49;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(253, 391);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 47;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(359, 391);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 48;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txbMaChiTietDonDat
            // 
            this.txbMaChiTietDonDat.Location = new System.Drawing.Point(159, 74);
            this.txbMaChiTietDonDat.Name = "txbMaChiTietDonDat";
            this.txbMaChiTietDonDat.ReadOnly = true;
            this.txbMaChiTietDonDat.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txbMaChiTietDonDat.Size = new System.Drawing.Size(122, 22);
            this.txbMaChiTietDonDat.TabIndex = 46;
            // 
            // txbSoTienThanhToan
            // 
            this.txbSoTienThanhToan.Location = new System.Drawing.Point(159, 162);
            this.txbSoTienThanhToan.Name = "txbSoTienThanhToan";
            this.txbSoTienThanhToan.ReadOnly = true;
            this.txbSoTienThanhToan.Size = new System.Drawing.Size(122, 22);
            this.txbSoTienThanhToan.TabIndex = 45;
            // 
            // txbMaSoLichTrinh
            // 
            this.txbMaSoLichTrinh.Location = new System.Drawing.Point(159, 29);
            this.txbMaSoLichTrinh.Name = "txbMaSoLichTrinh";
            this.txbMaSoLichTrinh.ReadOnly = true;
            this.txbMaSoLichTrinh.Size = new System.Drawing.Size(122, 22);
            this.txbMaSoLichTrinh.TabIndex = 44;
            // 
            // lblSoTienThanhToan
            // 
            this.lblSoTienThanhToan.AutoSize = true;
            this.lblSoTienThanhToan.Location = new System.Drawing.Point(23, 165);
            this.lblSoTienThanhToan.Name = "lblSoTienThanhToan";
            this.lblSoTienThanhToan.Size = new System.Drawing.Size(112, 16);
            this.lblSoTienThanhToan.TabIndex = 43;
            this.lblSoTienThanhToan.Text = "Số tiền thanh toán";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(23, 120);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(67, 16);
            this.lblTrangThai.TabIndex = 42;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblMaChiTietDonDat
            // 
            this.lblMaChiTietDonDat.AutoSize = true;
            this.lblMaChiTietDonDat.Location = new System.Drawing.Point(23, 77);
            this.lblMaChiTietDonDat.Name = "lblMaChiTietDonDat";
            this.lblMaChiTietDonDat.Size = new System.Drawing.Size(114, 16);
            this.lblMaChiTietDonDat.TabIndex = 41;
            this.lblMaChiTietDonDat.Text = "Mã chi tiết đơn đặt";
            // 
            // lblMaSoLichTrinh
            // 
            this.lblMaSoLichTrinh.AutoSize = true;
            this.lblMaSoLichTrinh.Location = new System.Drawing.Point(23, 35);
            this.lblMaSoLichTrinh.Name = "lblMaSoLichTrinh";
            this.lblMaSoLichTrinh.Size = new System.Drawing.Size(76, 16);
            this.lblMaSoLichTrinh.TabIndex = 40;
            this.lblMaSoLichTrinh.Text = "Mã lịch trình";
            // 
            // SuaLichTrinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 440);
            this.Controls.Add(this.txbGhiChu);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.cbTrangThai);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txbMaChiTietDonDat);
            this.Controls.Add(this.txbSoTienThanhToan);
            this.Controls.Add(this.txbMaSoLichTrinh);
            this.Controls.Add(this.lblSoTienThanhToan);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.lblMaChiTietDonDat);
            this.Controls.Add(this.lblMaSoLichTrinh);
            this.Name = "SuaLichTrinh";
            this.Text = "Cập nhật lịch trình";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txbGhiChu;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.ComboBox cbTrangThai;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txbMaChiTietDonDat;
        private System.Windows.Forms.TextBox txbSoTienThanhToan;
        private System.Windows.Forms.TextBox txbMaSoLichTrinh;
        private System.Windows.Forms.Label lblSoTienThanhToan;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblMaChiTietDonDat;
        private System.Windows.Forms.Label lblMaSoLichTrinh;
    }
}