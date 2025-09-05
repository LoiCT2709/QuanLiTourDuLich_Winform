namespace GUI
{
    partial class SuaDonDatTour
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
            this.lblThongTinChiTiet = new System.Windows.Forms.Label();
            this.lblNgayDat = new System.Windows.Forms.Label();
            this.lblMaDon = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.lblMaTour = new System.Windows.Forms.Label();
            this.cbNhanVienPT = new System.Windows.Forms.ComboBox();
            this.txbMaDon = new System.Windows.Forms.TextBox();
            this.lblNhanVienPT = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblThem = new System.Windows.Forms.Button();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.lblGia = new System.Windows.Forms.Label();
            this.cbKhachHang = new System.Windows.Forms.ComboBox();
            this.cbMaTour = new System.Windows.Forms.ComboBox();
            this.txbGia = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblTongThanhTien = new System.Windows.Forms.Label();
            this.dgvDSTour = new System.Windows.Forms.DataGridView();
            this.lblThongtinTour = new System.Windows.Forms.Label();
            this.cbTrangThai = new System.Windows.Forms.ComboBox();
            this.pnlThemTour = new System.Windows.Forms.Panel();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.txbTongThanhTien = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSTour)).BeginInit();
            this.pnlThemTour.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            this.SuspendLayout();
            // 
            // lblThongTinChiTiet
            // 
            this.lblThongTinChiTiet.AutoSize = true;
            this.lblThongTinChiTiet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTinChiTiet.Location = new System.Drawing.Point(26, 271);
            this.lblThongTinChiTiet.Name = "lblThongTinChiTiet";
            this.lblThongTinChiTiet.Size = new System.Drawing.Size(154, 25);
            this.lblThongTinChiTiet.TabIndex = 49;
            this.lblThongTinChiTiet.Text = "Thông tin chi tiết";
            // 
            // lblNgayDat
            // 
            this.lblNgayDat.AutoSize = true;
            this.lblNgayDat.Location = new System.Drawing.Point(36, 148);
            this.lblNgayDat.Name = "lblNgayDat";
            this.lblNgayDat.Size = new System.Drawing.Size(62, 16);
            this.lblNgayDat.TabIndex = 48;
            this.lblNgayDat.Text = "Ngày đặt";
            // 
            // lblMaDon
            // 
            this.lblMaDon.AutoSize = true;
            this.lblMaDon.Location = new System.Drawing.Point(36, 71);
            this.lblMaDon.Name = "lblMaDon";
            this.lblMaDon.Size = new System.Drawing.Size(52, 16);
            this.lblMaDon.TabIndex = 46;
            this.lblMaDon.Text = "Mã đơn";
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
            // cbNhanVienPT
            // 
            this.cbNhanVienPT.FormattingEnabled = true;
            this.cbNhanVienPT.Location = new System.Drawing.Point(182, 180);
            this.cbNhanVienPT.Name = "cbNhanVienPT";
            this.cbNhanVienPT.Size = new System.Drawing.Size(253, 24);
            this.cbNhanVienPT.TabIndex = 55;
            this.cbNhanVienPT.SelectedIndexChanged += new System.EventHandler(this.cbNhanVienPT_SelectedIndexChanged);
            // 
            // txbMaDon
            // 
            this.txbMaDon.Location = new System.Drawing.Point(182, 65);
            this.txbMaDon.Name = "txbMaDon";
            this.txbMaDon.ReadOnly = true;
            this.txbMaDon.Size = new System.Drawing.Size(122, 22);
            this.txbMaDon.TabIndex = 52;
            // 
            // lblNhanVienPT
            // 
            this.lblNhanVienPT.AutoSize = true;
            this.lblNhanVienPT.Location = new System.Drawing.Point(36, 188);
            this.lblNhanVienPT.Name = "lblNhanVienPT";
            this.lblNhanVienPT.Size = new System.Drawing.Size(124, 16);
            this.lblNhanVienPT.TabIndex = 51;
            this.lblNhanVienPT.Text = "Nhân viên phụ trách";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(36, 230);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(67, 16);
            this.lblTrangThai.TabIndex = 50;
            this.lblTrangThai.Text = "Trạng thái";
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
            // dtpNgayDat
            // 
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDat.Location = new System.Drawing.Point(182, 142);
            this.dtpNgayDat.Margin = new System.Windows.Forms.Padding(4);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(122, 22);
            this.dtpNgayDat.TabIndex = 53;
            this.dtpNgayDat.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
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
            // cbKhachHang
            // 
            this.cbKhachHang.FormattingEnabled = true;
            this.cbKhachHang.Location = new System.Drawing.Point(182, 103);
            this.cbKhachHang.Name = "cbKhachHang";
            this.cbKhachHang.Size = new System.Drawing.Size(253, 24);
            this.cbKhachHang.TabIndex = 54;
            this.cbKhachHang.SelectedIndexChanged += new System.EventHandler(this.cbKhachHang_SelectedIndexChanged);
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
            // txbGia
            // 
            this.txbGia.Location = new System.Drawing.Point(564, 15);
            this.txbGia.Name = "txbGia";
            this.txbGia.ReadOnly = true;
            this.txbGia.Size = new System.Drawing.Size(125, 22);
            this.txbGia.TabIndex = 18;
            this.txbGia.TextChanged += new System.EventHandler(this.txbGia_TextChanged);
            // 
            // btnLuu
            // 
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Location = new System.Drawing.Point(756, 642);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(75, 30);
            this.btnLuu.TabIndex = 61;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Location = new System.Drawing.Point(675, 642);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(75, 30);
            this.btnHuy.TabIndex = 60;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTongThanhTien
            // 
            this.lblTongThanhTien.AutoSize = true;
            this.lblTongThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongThanhTien.Location = new System.Drawing.Point(35, 647);
            this.lblTongThanhTien.Name = "lblTongThanhTien";
            this.lblTongThanhTien.Size = new System.Drawing.Size(134, 20);
            this.lblTongThanhTien.TabIndex = 59;
            this.lblTongThanhTien.Text = "Tổng Thành Tiền";
            // 
            // dgvDSTour
            // 
            this.dgvDSTour.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSTour.Location = new System.Drawing.Point(31, 356);
            this.dgvDSTour.Name = "dgvDSTour";
            this.dgvDSTour.RowHeadersVisible = false;
            this.dgvDSTour.RowHeadersWidth = 51;
            this.dgvDSTour.RowTemplate.Height = 24;
            this.dgvDSTour.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDSTour.Size = new System.Drawing.Size(800, 278);
            this.dgvDSTour.TabIndex = 58;
            this.dgvDSTour.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSTour_CellContentClick);
            // 
            // lblThongtinTour
            // 
            this.lblThongtinTour.AutoSize = true;
            this.lblThongtinTour.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongtinTour.Location = new System.Drawing.Point(26, 23);
            this.lblThongtinTour.Name = "lblThongtinTour";
            this.lblThongtinTour.Size = new System.Drawing.Size(140, 25);
            this.lblThongtinTour.TabIndex = 57;
            this.lblThongtinTour.Text = "Thông tin Tour";
            // 
            // cbTrangThai
            // 
            this.cbTrangThai.FormattingEnabled = true;
            this.cbTrangThai.Location = new System.Drawing.Point(182, 222);
            this.cbTrangThai.Name = "cbTrangThai";
            this.cbTrangThai.Size = new System.Drawing.Size(122, 24);
            this.cbTrangThai.TabIndex = 56;
            this.cbTrangThai.SelectedIndexChanged += new System.EventHandler(this.cbTrangThai_SelectedIndexChanged);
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
            this.pnlThemTour.Location = new System.Drawing.Point(31, 299);
            this.pnlThemTour.Name = "pnlThemTour";
            this.pnlThemTour.Size = new System.Drawing.Size(800, 51);
            this.pnlThemTour.TabIndex = 62;
            // 
            // numSoLuong
            // 
            this.numSoLuong.Location = new System.Drawing.Point(453, 16);
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(60, 22);
            this.numSoLuong.TabIndex = 17;
            this.numSoLuong.ValueChanged += new System.EventHandler(this.numSoLuong_ValueChanged);
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(36, 111);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(76, 16);
            this.lblKhachHang.TabIndex = 47;
            this.lblKhachHang.Text = "khách hàng";
            // 
            // txbTongThanhTien
            // 
            this.txbTongThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbTongThanhTien.Location = new System.Drawing.Point(204, 645);
            this.txbTongThanhTien.Name = "txbTongThanhTien";
            this.txbTongThanhTien.ReadOnly = true;
            this.txbTongThanhTien.Size = new System.Drawing.Size(180, 24);
            this.txbTongThanhTien.TabIndex = 63;
            this.txbTongThanhTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txbTongThanhTien.TextChanged += new System.EventHandler(this.txbTongThanhTien_TextChanged);
            // 
            // SuaDonDatTour
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 694);
            this.Controls.Add(this.lblThongTinChiTiet);
            this.Controls.Add(this.lblNgayDat);
            this.Controls.Add(this.lblMaDon);
            this.Controls.Add(this.cbNhanVienPT);
            this.Controls.Add(this.txbMaDon);
            this.Controls.Add(this.lblNhanVienPT);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.dtpNgayDat);
            this.Controls.Add(this.cbKhachHang);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTongThanhTien);
            this.Controls.Add(this.dgvDSTour);
            this.Controls.Add(this.lblThongtinTour);
            this.Controls.Add(this.cbTrangThai);
            this.Controls.Add(this.pnlThemTour);
            this.Controls.Add(this.lblKhachHang);
            this.Controls.Add(this.txbTongThanhTien);
            this.Name = "SuaDonDatTour";
            this.Text = "Sửa đơn đặt tour";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSTour)).EndInit();
            this.pnlThemTour.ResumeLayout(false);
            this.pnlThemTour.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblThongTinChiTiet;
        private System.Windows.Forms.Label lblNgayDat;
        private System.Windows.Forms.Label lblMaDon;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Label lblMaTour;
        private System.Windows.Forms.ComboBox cbNhanVienPT;
        private System.Windows.Forms.TextBox txbMaDon;
        private System.Windows.Forms.Label lblNhanVienPT;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Button lblThem;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.ComboBox cbKhachHang;
        private System.Windows.Forms.ComboBox cbMaTour;
        private System.Windows.Forms.TextBox txbGia;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblTongThanhTien;
        private System.Windows.Forms.DataGridView dgvDSTour;
        private System.Windows.Forms.Label lblThongtinTour;
        private System.Windows.Forms.ComboBox cbTrangThai;
        private System.Windows.Forms.Panel pnlThemTour;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.TextBox txbTongThanhTien;
    }
}