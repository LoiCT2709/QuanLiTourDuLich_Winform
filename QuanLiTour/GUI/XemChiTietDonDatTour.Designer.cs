namespace GUI
{
    partial class XemChiTietDonDatTour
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
            this.txbTongThanhTien = new System.Windows.Forms.TextBox();
            this.lblTongThanhTien = new System.Windows.Forms.Label();
            this.dgvDSTour = new System.Windows.Forms.DataGridView();
            this.lblThongtinTour = new System.Windows.Forms.Label();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.txbMaDon = new System.Windows.Forms.TextBox();
            this.lblNhanVienPT = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblThongTinChiTiet = new System.Windows.Forms.Label();
            this.lblNgayDat = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblMaDon = new System.Windows.Forms.Label();
            this.txbKhachHang = new System.Windows.Forms.TextBox();
            this.txbNhanVienPT = new System.Windows.Forms.TextBox();
            this.txbTrangThai = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSTour)).BeginInit();
            this.SuspendLayout();
            // 
            // txbTongThanhTien
            // 
            this.txbTongThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbTongThanhTien.Location = new System.Drawing.Point(633, 651);
            this.txbTongThanhTien.Name = "txbTongThanhTien";
            this.txbTongThanhTien.ReadOnly = true;
            this.txbTongThanhTien.Size = new System.Drawing.Size(180, 24);
            this.txbTongThanhTien.TabIndex = 45;
            this.txbTongThanhTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTongThanhTien
            // 
            this.lblTongThanhTien.AutoSize = true;
            this.lblTongThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongThanhTien.Location = new System.Drawing.Point(464, 653);
            this.lblTongThanhTien.Name = "lblTongThanhTien";
            this.lblTongThanhTien.Size = new System.Drawing.Size(134, 20);
            this.lblTongThanhTien.TabIndex = 41;
            this.lblTongThanhTien.Text = "Tổng Thành Tiền";
            // 
            // dgvDSTour
            // 
            this.dgvDSTour.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSTour.Location = new System.Drawing.Point(14, 321);
            this.dgvDSTour.Name = "dgvDSTour";
            this.dgvDSTour.RowHeadersVisible = false;
            this.dgvDSTour.RowHeadersWidth = 51;
            this.dgvDSTour.RowTemplate.Height = 24;
            this.dgvDSTour.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDSTour.Size = new System.Drawing.Size(800, 319);
            this.dgvDSTour.TabIndex = 40;
            // 
            // lblThongtinTour
            // 
            this.lblThongtinTour.AutoSize = true;
            this.lblThongtinTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongtinTour.Location = new System.Drawing.Point(9, 29);
            this.lblThongtinTour.Name = "lblThongtinTour";
            this.lblThongtinTour.Size = new System.Drawing.Size(140, 25);
            this.lblThongtinTour.TabIndex = 39;
            this.lblThongtinTour.Text = "Thông tin Tour";
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.Enabled = false;
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDat.Location = new System.Drawing.Point(165, 148);
            this.dtpNgayDat.Margin = new System.Windows.Forms.Padding(4);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(122, 22);
            this.dtpNgayDat.TabIndex = 35;
            this.dtpNgayDat.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // txbMaDon
            // 
            this.txbMaDon.Location = new System.Drawing.Point(165, 71);
            this.txbMaDon.Name = "txbMaDon";
            this.txbMaDon.ReadOnly = true;
            this.txbMaDon.Size = new System.Drawing.Size(122, 22);
            this.txbMaDon.TabIndex = 34;
            // 
            // lblNhanVienPT
            // 
            this.lblNhanVienPT.AutoSize = true;
            this.lblNhanVienPT.Location = new System.Drawing.Point(19, 194);
            this.lblNhanVienPT.Name = "lblNhanVienPT";
            this.lblNhanVienPT.Size = new System.Drawing.Size(124, 16);
            this.lblNhanVienPT.TabIndex = 33;
            this.lblNhanVienPT.Text = "Nhân viên phụ trách";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(19, 236);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(67, 16);
            this.lblTrangThai.TabIndex = 32;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblThongTinChiTiet
            // 
            this.lblThongTinChiTiet.AutoSize = true;
            this.lblThongTinChiTiet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTinChiTiet.Location = new System.Drawing.Point(9, 277);
            this.lblThongTinChiTiet.Name = "lblThongTinChiTiet";
            this.lblThongTinChiTiet.Size = new System.Drawing.Size(154, 25);
            this.lblThongTinChiTiet.TabIndex = 31;
            this.lblThongTinChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblNgayDat
            // 
            this.lblNgayDat.AutoSize = true;
            this.lblNgayDat.Location = new System.Drawing.Point(19, 154);
            this.lblNgayDat.Name = "lblNgayDat";
            this.lblNgayDat.Size = new System.Drawing.Size(62, 16);
            this.lblNgayDat.TabIndex = 30;
            this.lblNgayDat.Text = "Ngày đặt";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(19, 117);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(76, 16);
            this.lblKhachHang.TabIndex = 29;
            this.lblKhachHang.Text = "khách hàng";
            // 
            // lblMaDon
            // 
            this.lblMaDon.AutoSize = true;
            this.lblMaDon.Location = new System.Drawing.Point(19, 77);
            this.lblMaDon.Name = "lblMaDon";
            this.lblMaDon.Size = new System.Drawing.Size(52, 16);
            this.lblMaDon.TabIndex = 28;
            this.lblMaDon.Text = "Mã đơn";
            // 
            // txbKhachHang
            // 
            this.txbKhachHang.Location = new System.Drawing.Point(165, 111);
            this.txbKhachHang.Name = "txbKhachHang";
            this.txbKhachHang.ReadOnly = true;
            this.txbKhachHang.Size = new System.Drawing.Size(253, 22);
            this.txbKhachHang.TabIndex = 46;
            // 
            // txbNhanVienPT
            // 
            this.txbNhanVienPT.Location = new System.Drawing.Point(165, 188);
            this.txbNhanVienPT.Name = "txbNhanVienPT";
            this.txbNhanVienPT.ReadOnly = true;
            this.txbNhanVienPT.Size = new System.Drawing.Size(253, 22);
            this.txbNhanVienPT.TabIndex = 47;
            // 
            // txbTrangThai
            // 
            this.txbTrangThai.Location = new System.Drawing.Point(165, 230);
            this.txbTrangThai.Name = "txbTrangThai";
            this.txbTrangThai.ReadOnly = true;
            this.txbTrangThai.Size = new System.Drawing.Size(122, 22);
            this.txbTrangThai.TabIndex = 49;
            // 
            // XemChiTietDonDatTour
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(823, 686);
            this.Controls.Add(this.txbTrangThai);
            this.Controls.Add(this.txbNhanVienPT);
            this.Controls.Add(this.txbKhachHang);
            this.Controls.Add(this.txbTongThanhTien);
            this.Controls.Add(this.lblTongThanhTien);
            this.Controls.Add(this.dgvDSTour);
            this.Controls.Add(this.lblThongtinTour);
            this.Controls.Add(this.dtpNgayDat);
            this.Controls.Add(this.txbMaDon);
            this.Controls.Add(this.lblNhanVienPT);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.lblThongTinChiTiet);
            this.Controls.Add(this.lblNgayDat);
            this.Controls.Add(this.lblKhachHang);
            this.Controls.Add(this.lblMaDon);
            this.Name = "XemChiTietDonDatTour";
            this.Text = "Xem chi tiết đơn đặt tour";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSTour)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txbTongThanhTien;
        private System.Windows.Forms.Label lblTongThanhTien;
        private System.Windows.Forms.DataGridView dgvDSTour;
        private System.Windows.Forms.Label lblThongtinTour;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.TextBox txbMaDon;
        private System.Windows.Forms.Label lblNhanVienPT;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblThongTinChiTiet;
        private System.Windows.Forms.Label lblNgayDat;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblMaDon;
        private System.Windows.Forms.TextBox txbKhachHang;
        private System.Windows.Forms.TextBox txbNhanVienPT;
        private System.Windows.Forms.TextBox txbTrangThai;
    }
}