namespace GUI
{
    partial class ThemDonDatTour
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
            this.lblMaDon = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblNgayDat = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.lblMaTour = new System.Windows.Forms.Label();
            this.lblThongTinChiTiet = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblNhanVienPT = new System.Windows.Forms.Label();
            this.txbMaDon = new System.Windows.Forms.TextBox();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.cbKhachHang = new System.Windows.Forms.ComboBox();
            this.cbNhanVienPT = new System.Windows.Forms.ComboBox();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblThem = new System.Windows.Forms.Button();
            this.cbMaTour = new System.Windows.Forms.ComboBox();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.txbGia = new System.Windows.Forms.TextBox();
            this.cbTrangThai = new System.Windows.Forms.ComboBox();
            this.lblThongtinTour = new System.Windows.Forms.Label();
            this.dgvDSTour = new System.Windows.Forms.DataGridView();
            this.lblTongThanhTien = new System.Windows.Forms.Label();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.pnlThemTour = new System.Windows.Forms.Panel();
            this.txbTongThanhTien = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSTour)).BeginInit();
            this.pnlThemTour.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMaDon
            // 
            this.lblMaDon.AutoSize = true;
            this.lblMaDon.Location = new System.Drawing.Point(22, 61);
            this.lblMaDon.Name = "lblMaDon";
            this.lblMaDon.Size = new System.Drawing.Size(52, 16);
            this.lblMaDon.TabIndex = 0;
            this.lblMaDon.Text = "Mã đơn";
            this.lblMaDon.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(22, 101);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(76, 16);
            this.lblKhachHang.TabIndex = 1;
            this.lblKhachHang.Text = "khách hàng";
            // 
            // lblNgayDat
            // 
            this.lblNgayDat.AutoSize = true;
            this.lblNgayDat.Location = new System.Drawing.Point(22, 138);
            this.lblNgayDat.Name = "lblNgayDat";
            this.lblNgayDat.Size = new System.Drawing.Size(62, 16);
            this.lblNgayDat.TabIndex = 2;
            this.lblNgayDat.Text = "Ngày đặt";
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(387, 18);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(60, 16);
            this.lblSoLuong.TabIndex = 3;
            this.lblSoLuong.Text = "Số lượng";
            // 
            // lblMaTour
            // 
            this.lblMaTour.AutoSize = true;
            this.lblMaTour.Location = new System.Drawing.Point(5, 18);
            this.lblMaTour.Name = "lblMaTour";
            this.lblMaTour.Size = new System.Drawing.Size(57, 16);
            this.lblMaTour.TabIndex = 4;
            this.lblMaTour.Text = "Mã Tour";
            // 
            // lblThongTinChiTiet
            // 
            this.lblThongTinChiTiet.AutoSize = true;
            this.lblThongTinChiTiet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTinChiTiet.Location = new System.Drawing.Point(12, 261);
            this.lblThongTinChiTiet.Name = "lblThongTinChiTiet";
            this.lblThongTinChiTiet.Size = new System.Drawing.Size(154, 25);
            this.lblThongTinChiTiet.TabIndex = 5;
            this.lblThongTinChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(22, 220);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(67, 16);
            this.lblTrangThai.TabIndex = 6;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblNhanVienPT
            // 
            this.lblNhanVienPT.AutoSize = true;
            this.lblNhanVienPT.Location = new System.Drawing.Point(22, 178);
            this.lblNhanVienPT.Name = "lblNhanVienPT";
            this.lblNhanVienPT.Size = new System.Drawing.Size(124, 16);
            this.lblNhanVienPT.TabIndex = 7;
            this.lblNhanVienPT.Text = "Nhân viên phụ trách";
            // 
            // txbMaDon
            // 
            this.txbMaDon.Location = new System.Drawing.Point(168, 55);
            this.txbMaDon.Name = "txbMaDon";
            this.txbMaDon.ReadOnly = true;
            this.txbMaDon.Size = new System.Drawing.Size(122, 22);
            this.txbMaDon.TabIndex = 8;
            this.txbMaDon.TextChanged += new System.EventHandler(this.txbMaDon_TextChanged);
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDat.Location = new System.Drawing.Point(168, 132);
            this.dtpNgayDat.Margin = new System.Windows.Forms.Padding(4);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(122, 22);
            this.dtpNgayDat.TabIndex = 11;
            this.dtpNgayDat.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // cbKhachHang
            // 
            this.cbKhachHang.FormattingEnabled = true;
            this.cbKhachHang.Location = new System.Drawing.Point(168, 93);
            this.cbKhachHang.Name = "cbKhachHang";
            this.cbKhachHang.Size = new System.Drawing.Size(253, 24);
            this.cbKhachHang.TabIndex = 12;
            this.cbKhachHang.SelectedIndexChanged += new System.EventHandler(this.cbKhachHang_SelectedIndexChanged);
            // 
            // cbNhanVienPT
            // 
            this.cbNhanVienPT.FormattingEnabled = true;
            this.cbNhanVienPT.Location = new System.Drawing.Point(168, 170);
            this.cbNhanVienPT.Name = "cbNhanVienPT";
            this.cbNhanVienPT.Size = new System.Drawing.Size(253, 24);
            this.cbNhanVienPT.TabIndex = 13;
            this.cbNhanVienPT.SelectedIndexChanged += new System.EventHandler(this.cbNhanVienPT_SelectedIndexChanged);
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.Location = new System.Drawing.Point(530, 18);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(28, 16);
            this.lblGia.TabIndex = 14;
            this.lblGia.Text = "Giá";
            // 
            // lblThem
            // 
            this.lblThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThem.Location = new System.Drawing.Point(714, 10);
            this.lblThem.Name = "lblThem";
            this.lblThem.Size = new System.Drawing.Size(75, 30);
            this.lblThem.TabIndex = 15;
            this.lblThem.Text = "Thêm";
            this.lblThem.UseVisualStyleBackColor = true;
            this.lblThem.Click += new System.EventHandler(this.lblThem_Click);
            // 
            // cbMaTour
            // 
            this.cbMaTour.FormattingEnabled = true;
            this.cbMaTour.Location = new System.Drawing.Point(68, 15);
            this.cbMaTour.Name = "cbMaTour";
            this.cbMaTour.Size = new System.Drawing.Size(300, 24);
            this.cbMaTour.TabIndex = 16;
            this.cbMaTour.SelectedIndexChanged += new System.EventHandler(this.cbMaTour_SelectedIndexChanged);
            // 
            // numSoLuong
            // 
            this.numSoLuong.Location = new System.Drawing.Point(453, 16);
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(60, 22);
            this.numSoLuong.TabIndex = 17;
            // 
            // txbGia
            // 
            this.txbGia.Location = new System.Drawing.Point(564, 15);
            this.txbGia.Name = "txbGia";
            this.txbGia.ReadOnly = true;
            this.txbGia.Size = new System.Drawing.Size(125, 22);
            this.txbGia.TabIndex = 18;
            // 
            // cbTrangThai
            // 
            this.cbTrangThai.FormattingEnabled = true;
            this.cbTrangThai.Location = new System.Drawing.Point(168, 212);
            this.cbTrangThai.Name = "cbTrangThai";
            this.cbTrangThai.Size = new System.Drawing.Size(122, 24);
            this.cbTrangThai.TabIndex = 19;
            this.cbTrangThai.SelectedIndexChanged += new System.EventHandler(this.cbTrangThai_SelectedIndexChanged);
            // 
            // lblThongtinTour
            // 
            this.lblThongtinTour.AutoSize = true;
            this.lblThongtinTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongtinTour.Location = new System.Drawing.Point(12, 13);
            this.lblThongtinTour.Name = "lblThongtinTour";
            this.lblThongtinTour.Size = new System.Drawing.Size(140, 25);
            this.lblThongtinTour.TabIndex = 20;
            this.lblThongtinTour.Text = "Thông tin Tour";
            // 
            // dgvDSTour
            // 
            this.dgvDSTour.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSTour.Location = new System.Drawing.Point(17, 346);
            this.dgvDSTour.Name = "dgvDSTour";
            this.dgvDSTour.RowHeadersVisible = false;
            this.dgvDSTour.RowHeadersWidth = 51;
            this.dgvDSTour.RowTemplate.Height = 24;
            this.dgvDSTour.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDSTour.Size = new System.Drawing.Size(800, 278);
            this.dgvDSTour.TabIndex = 21;
            // 
            // lblTongThanhTien
            // 
            this.lblTongThanhTien.AutoSize = true;
            this.lblTongThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongThanhTien.Location = new System.Drawing.Point(21, 637);
            this.lblTongThanhTien.Name = "lblTongThanhTien";
            this.lblTongThanhTien.Size = new System.Drawing.Size(134, 20);
            this.lblTongThanhTien.TabIndex = 23;
            this.lblTongThanhTien.Text = "Tổng Thành Tiền";
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Location = new System.Drawing.Point(661, 632);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(75, 30);
            this.btnHuy.TabIndex = 24;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Location = new System.Drawing.Point(742, 632);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(75, 30);
            this.btnLuu.TabIndex = 25;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // pnlThemTour
            // 
            this.pnlThemTour.Controls.Add(this.lblThem);
            this.pnlThemTour.Controls.Add(this.lblSoLuong);
            this.pnlThemTour.Controls.Add(this.lblMaTour);
            this.pnlThemTour.Controls.Add(this.lblGia);
            this.pnlThemTour.Controls.Add(this.cbMaTour);
            this.pnlThemTour.Controls.Add(this.numSoLuong);
            this.pnlThemTour.Controls.Add(this.txbGia);
            this.pnlThemTour.Location = new System.Drawing.Point(17, 289);
            this.pnlThemTour.Name = "pnlThemTour";
            this.pnlThemTour.Size = new System.Drawing.Size(800, 51);
            this.pnlThemTour.TabIndex = 26;
            // 
            // txbTongThanhTien
            // 
            this.txbTongThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbTongThanhTien.Location = new System.Drawing.Point(190, 635);
            this.txbTongThanhTien.Name = "txbTongThanhTien";
            this.txbTongThanhTien.ReadOnly = true;
            this.txbTongThanhTien.Size = new System.Drawing.Size(180, 24);
            this.txbTongThanhTien.TabIndex = 27;
            this.txbTongThanhTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // ThemDonDatTour
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(833, 674);
            this.Controls.Add(this.txbTongThanhTien);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTongThanhTien);
            this.Controls.Add(this.dgvDSTour);
            this.Controls.Add(this.lblThongtinTour);
            this.Controls.Add(this.cbTrangThai);
            this.Controls.Add(this.cbNhanVienPT);
            this.Controls.Add(this.cbKhachHang);
            this.Controls.Add(this.dtpNgayDat);
            this.Controls.Add(this.txbMaDon);
            this.Controls.Add(this.lblNhanVienPT);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.lblThongTinChiTiet);
            this.Controls.Add(this.lblNgayDat);
            this.Controls.Add(this.lblKhachHang);
            this.Controls.Add(this.lblMaDon);
            this.Controls.Add(this.pnlThemTour);
            this.Name = "ThemDonDatTour";
            this.Text = "Thêm đơn đặt tour";
            this.Load += new System.EventHandler(this.ThemDonDatTour_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSTour)).EndInit();
            this.pnlThemTour.ResumeLayout(false);
            this.pnlThemTour.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMaDon;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblNgayDat;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Label lblMaTour;
        private System.Windows.Forms.Label lblThongTinChiTiet;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblNhanVienPT;
        private System.Windows.Forms.TextBox txbMaDon;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.ComboBox cbKhachHang;
        private System.Windows.Forms.ComboBox cbNhanVienPT;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.Button lblThem;
        private System.Windows.Forms.ComboBox cbMaTour;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.TextBox txbGia;
        private System.Windows.Forms.ComboBox cbTrangThai;
        private System.Windows.Forms.Label lblThongtinTour;
        private System.Windows.Forms.DataGridView dgvDSTour;
        private System.Windows.Forms.Label lblTongThanhTien;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Panel pnlThemTour;
        private System.Windows.Forms.TextBox txbTongThanhTien;
    }
}