using System.Windows.Forms;
using System.Drawing;

namespace GUI
{
    partial class QuanLiDonDatTour
    {
        private System.ComponentModel.IContainer components = null;

        // Hủy tài nguyên
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.txtMaDon = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvDonDatTour = new System.Windows.Forms.DataGridView();
            this.grpChiTietDon = new System.Windows.Forms.GroupBox();
            this.txtMaTour = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaKhachHang = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpNgayDatChiTiet = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.btnTaoDonMoi = new System.Windows.Forms.Button();
            this.btnSuaDon = new System.Windows.Forms.Button();
            this.btnXoaDon = new System.Windows.Forms.Button();
            this.btnXemChiTiet = new System.Windows.Forms.Button();
            this.grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonDatTour)).BeginInit();
            this.grpChiTietDon.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimKiem.BackColor = System.Drawing.Color.White;
            this.grpTimKiem.Controls.Add(this.txtMaDon);
            this.grpTimKiem.Controls.Add(this.label1);
            this.grpTimKiem.Controls.Add(this.txtTenKH);
            this.grpTimKiem.Controls.Add(this.label2);
            this.grpTimKiem.Controls.Add(this.dtpNgayDat);
            this.grpTimKiem.Controls.Add(this.label3);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.grpTimKiem.Location = new System.Drawing.Point(30, 31);
            this.grpTimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpTimKiem.Size = new System.Drawing.Size(819, 154);
            this.grpTimKiem.TabIndex = 1;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Tìm kiếm đơn đặt tour";
            // 
            // txtMaDon
            // 
            this.txtMaDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaDon.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMaDon.Location = new System.Drawing.Point(150, 46);
            this.txtMaDon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaDon.Name = "txtMaDon";
            this.txtMaDon.Size = new System.Drawing.Size(161, 37);
            this.txtMaDon.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label1.Location = new System.Drawing.Point(30, 54);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã đơn:";
            // 
            // txtTenKH
            // 
            this.txtTenKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenKH.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTenKH.Location = new System.Drawing.Point(414, 49);
            this.txtTenKH.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.Size = new System.Drawing.Size(192, 37);
            this.txtTenKH.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label2.Location = new System.Drawing.Point(319, 49);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên KH:";
            // 
            // dtpNgayDat
            // 
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDat.Location = new System.Drawing.Point(150, 100);
            this.dtpNgayDat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(223, 37);
            this.dtpNgayDat.TabIndex = 2;
            this.dtpNgayDat.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.dtpNgayDat.ValueChanged += new System.EventHandler(this.dtpNgayDat_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label3.Location = new System.Drawing.Point(30, 108);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 30);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ngày đặt:";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(623, 42);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(169, 48);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            this.btnTimKiem.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnTimKiem.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // dgvDonDatTour
            // 
            this.dgvDonDatTour.AllowUserToAddRows = false;
            this.dgvDonDatTour.AllowUserToDeleteRows = false;
            this.dgvDonDatTour.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDonDatTour.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonDatTour.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonDatTour.Location = new System.Drawing.Point(30, 200);
            this.dgvDonDatTour.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvDonDatTour.Name = "dgvDonDatTour";
            this.dgvDonDatTour.ReadOnly = true;
            this.dgvDonDatTour.RowHeadersVisible = false;
            this.dgvDonDatTour.RowHeadersWidth = 51;
            this.dgvDonDatTour.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonDatTour.Size = new System.Drawing.Size(819, 615);
            this.dgvDonDatTour.TabIndex = 2;
            this.dgvDonDatTour.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDonDatTour_CellContentClick);
            // 
            // grpChiTietDon
            // 
            this.grpChiTietDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpChiTietDon.BackColor = System.Drawing.Color.White;
            this.grpChiTietDon.Controls.Add(this.txtMaTour);
            this.grpChiTietDon.Controls.Add(this.label4);
            this.grpChiTietDon.Controls.Add(this.txtMaKhachHang);
            this.grpChiTietDon.Controls.Add(this.label5);
            this.grpChiTietDon.Controls.Add(this.dtpNgayDatChiTiet);
            this.grpChiTietDon.Controls.Add(this.label6);
            this.grpChiTietDon.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.grpChiTietDon.Location = new System.Drawing.Point(868, 14);
            this.grpChiTietDon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChiTietDon.Name = "grpChiTietDon";
            this.grpChiTietDon.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpChiTietDon.Size = new System.Drawing.Size(330, 231);
            this.grpChiTietDon.TabIndex = 3;
            this.grpChiTietDon.TabStop = false;
            this.grpChiTietDon.Text = "Chi tiết đơn đặt tour";
            // 
            // txtMaTour
            // 
            this.txtMaTour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaTour.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMaTour.Location = new System.Drawing.Point(146, 54);
            this.txtMaTour.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaTour.Name = "txtMaTour";
            this.txtMaTour.Size = new System.Drawing.Size(176, 37);
            this.txtMaTour.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label4.Location = new System.Drawing.Point(30, 54);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 30);
            this.label4.TabIndex = 1;
            this.label4.Text = "Mã tour:";
            // 
            // txtMaKhachHang
            // 
            this.txtMaKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaKhachHang.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMaKhachHang.Location = new System.Drawing.Point(146, 101);
            this.txtMaKhachHang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaKhachHang.Name = "txtMaKhachHang";
            this.txtMaKhachHang.Size = new System.Drawing.Size(176, 37);
            this.txtMaKhachHang.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label5.Location = new System.Drawing.Point(30, 108);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 30);
            this.label5.TabIndex = 2;
            this.label5.Text = "Mã KH:";
            // 
            // dtpNgayDatChiTiet
            // 
            this.dtpNgayDatChiTiet.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDatChiTiet.Location = new System.Drawing.Point(144, 154);
            this.dtpNgayDatChiTiet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpNgayDatChiTiet.Name = "dtpNgayDatChiTiet";
            this.dtpNgayDatChiTiet.Size = new System.Drawing.Size(178, 37);
            this.dtpNgayDatChiTiet.TabIndex = 2;
            this.dtpNgayDatChiTiet.Value = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label6.Location = new System.Drawing.Point(30, 161);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 30);
            this.label6.TabIndex = 3;
            this.label6.Text = "Ngày đặt:";
            // 
            // btnTaoDonMoi
            // 
            this.btnTaoDonMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTaoDonMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnTaoDonMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoDonMoi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTaoDonMoi.ForeColor = System.Drawing.Color.White;
            this.btnTaoDonMoi.Location = new System.Drawing.Point(868, 274);
            this.btnTaoDonMoi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTaoDonMoi.Name = "btnTaoDonMoi";
            this.btnTaoDonMoi.Size = new System.Drawing.Size(196, 54);
            this.btnTaoDonMoi.TabIndex = 4;
            this.btnTaoDonMoi.Text = "Tạo đơn mới";
            this.btnTaoDonMoi.UseVisualStyleBackColor = false;
            this.btnTaoDonMoi.Click += new System.EventHandler(this.btnTaoDonMoi_Click);
            this.btnTaoDonMoi.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnTaoDonMoi.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnSuaDon
            // 
            this.btnSuaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSuaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSuaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaDon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSuaDon.ForeColor = System.Drawing.Color.White;
            this.btnSuaDon.Location = new System.Drawing.Point(869, 338);
            this.btnSuaDon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSuaDon.Name = "btnSuaDon";
            this.btnSuaDon.Size = new System.Drawing.Size(135, 54);
            this.btnSuaDon.TabIndex = 5;
            this.btnSuaDon.Text = "Sửa";
            this.btnSuaDon.UseVisualStyleBackColor = false;
            this.btnSuaDon.Click += new System.EventHandler(this.btnSuaDon_Click);
            this.btnSuaDon.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnSuaDon.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnXoaDon
            // 
            this.btnXoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnXoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaDon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnXoaDon.ForeColor = System.Drawing.Color.White;
            this.btnXoaDon.Location = new System.Drawing.Point(869, 402);
            this.btnXoaDon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoaDon.Name = "btnXoaDon";
            this.btnXoaDon.Size = new System.Drawing.Size(135, 54);
            this.btnXoaDon.TabIndex = 6;
            this.btnXoaDon.Text = "Xóa";
            this.btnXoaDon.UseVisualStyleBackColor = false;
            this.btnXoaDon.Click += new System.EventHandler(this.btnXoaDon_Click);
            this.btnXoaDon.MouseEnter += new System.EventHandler(this.btnXoaDon_MouseEnter);
            this.btnXoaDon.MouseLeave += new System.EventHandler(this.btnXoaDon_MouseLeave);
            // 
            // btnXemChiTiet
            // 
            this.btnXemChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXemChiTiet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnXemChiTiet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemChiTiet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnXemChiTiet.ForeColor = System.Drawing.Color.White;
            this.btnXemChiTiet.Location = new System.Drawing.Point(869, 477);
            this.btnXemChiTiet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXemChiTiet.Name = "btnXemChiTiet";
            this.btnXemChiTiet.Size = new System.Drawing.Size(195, 54);
            this.btnXemChiTiet.TabIndex = 7;
            this.btnXemChiTiet.Text = "Xem chi tiết";
            this.btnXemChiTiet.UseVisualStyleBackColor = false;
            this.btnXemChiTiet.Click += new System.EventHandler(this.btnXemChiTiet_Click);
            this.btnXemChiTiet.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnXemChiTiet.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // QuanLiDonDatTour
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1590, 922);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.dgvDonDatTour);
            this.Controls.Add(this.grpChiTietDon);
            this.Controls.Add(this.btnTaoDonMoi);
            this.Controls.Add(this.btnSuaDon);
            this.Controls.Add(this.btnXoaDon);
            this.Controls.Add(this.btnXemChiTiet);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "QuanLiDonDatTour";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý đơn đặt tour";
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonDatTour)).EndInit();
            this.grpChiTietDon.ResumeLayout(false);
            this.grpChiTietDon.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.TextBox txtMaDon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTimKiem;

        private System.Windows.Forms.DataGridView dgvDonDatTour;

        private System.Windows.Forms.GroupBox grpChiTietDon;
        private System.Windows.Forms.TextBox txtMaTour;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMaKhachHang;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpNgayDatChiTiet;
        private System.Windows.Forms.Label label6;

        private System.Windows.Forms.Button btnTaoDonMoi;
        private System.Windows.Forms.Button btnSuaDon;
        private System.Windows.Forms.Button btnXoaDon;
        private System.Windows.Forms.Button btnXemChiTiet;

        // Thêm các sự kiện Hover
        private void btn_MouseEnter(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == btnTaoDonMoi || btn == btnXemChiTiet)
                btn.BackColor = System.Drawing.Color.FromArgb(33, 147, 81); // #219351
            else if (btn == btnSuaDon || btn == btnTimKiem)
                btn.BackColor = System.Drawing.Color.FromArgb(41, 128, 185); // #2980B9
        }

        private void btn_MouseLeave(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == btnTaoDonMoi)
                btn.BackColor = System.Drawing.Color.FromArgb(39, 174, 96); // #27AE60
            else if (btn == btnXemChiTiet)
                btn.BackColor = System.Drawing.Color.FromArgb(46, 204, 113); // #2ECC71
            else if (btn == btnSuaDon || btn == btnTimKiem)
                btn.BackColor = System.Drawing.Color.FromArgb(52, 152, 219); // #3498DB
        }

        private void btnXoaDon_MouseEnter(object sender, System.EventArgs e)
        {
            this.btnXoaDon.BackColor = System.Drawing.Color.FromArgb(192, 57, 43); // #C0392B
        }

        private void btnXoaDon_MouseLeave(object sender, System.EventArgs e)
        {
            this.btnXoaDon.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); // #E74C3C
        }
    }
}