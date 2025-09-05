using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    partial class ThemTour
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txbTenTour;
        private System.Windows.Forms.ComboBox cbLoaiTour;
        private System.Windows.Forms.TextBox txbGia;
        private System.Windows.Forms.ComboBox cbPTVanChuyen;
        private System.Windows.Forms.DateTimePicker dtpThoiGian;
        private System.Windows.Forms.NumericUpDown numSoLuongToiDa;
        private System.Windows.Forms.TextBox txbMoTa;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txbTenTour = new System.Windows.Forms.TextBox();
            this.cbLoaiTour = new System.Windows.Forms.ComboBox();
            this.txbGia = new System.Windows.Forms.TextBox();
            this.cbPTVanChuyen = new System.Windows.Forms.ComboBox();
            this.dtpThoiGian = new System.Windows.Forms.DateTimePicker();
            this.numSoLuongToiDa = new System.Windows.Forms.NumericUpDown();
            this.txbMoTa = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTenTour = new System.Windows.Forms.Label();
            this.lblLoaiTour = new System.Windows.Forms.Label();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblPTVanChuyen = new System.Windows.Forms.Label();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.lblSoLuongToiDa = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuongToiDa)).BeginInit();
            this.SuspendLayout();
            // 
            // txbTenTour
            // 
            this.txbTenTour.Location = new System.Drawing.Point(150, 20);
            this.txbTenTour.Name = "txbTenTour";
            this.txbTenTour.Size = new System.Drawing.Size(200, 22);
            this.txbTenTour.TabIndex = 0;
            // 
            // cbLoaiTour
            // 
            this.cbLoaiTour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLoaiTour.FormattingEnabled = true;
            this.cbLoaiTour.Items.AddRange(new object[] {
            "Tiết kiệm",
            "Tiêu chuẩn",
            "Cao cấp"});
            this.cbLoaiTour.Location = new System.Drawing.Point(150, 60);
            this.cbLoaiTour.Name = "cbLoaiTour";
            this.cbLoaiTour.Size = new System.Drawing.Size(121, 24);
            this.cbLoaiTour.TabIndex = 1;
            this.cbLoaiTour.SelectedIndexChanged += new System.EventHandler(this.cbLoaiTour_SelectedIndexChanged);
            // 
            // txbGia
            // 
            this.txbGia.Location = new System.Drawing.Point(150, 100);
            this.txbGia.Name = "txbGia";
            this.txbGia.Size = new System.Drawing.Size(200, 22);
            this.txbGia.TabIndex = 2;
            // 
            // cbPTVanChuyen
            // 
            this.cbPTVanChuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPTVanChuyen.FormattingEnabled = true;
            this.cbPTVanChuyen.Items.AddRange(new object[] {
            "Máy bay",
            "Ô tô",
            "Xe khách",
            "Tàu hỏa",
            "Cáp treo",
            "Thuyền",
            "Tàu cao tốc",
            "Du thuyền"});
            this.cbPTVanChuyen.Location = new System.Drawing.Point(150, 140);
            this.cbPTVanChuyen.Name = "cbPTVanChuyen";
            this.cbPTVanChuyen.Size = new System.Drawing.Size(121, 24);
            this.cbPTVanChuyen.TabIndex = 3;
            this.cbPTVanChuyen.SelectedIndexChanged += new System.EventHandler(this.cbPTVanChuyen_SelectedIndexChanged);
            // 
            // dtpThoiGian
            // 
            this.dtpThoiGian.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpThoiGian.Location = new System.Drawing.Point(150, 180);
            this.dtpThoiGian.Name = "dtpThoiGian";
            this.dtpThoiGian.Size = new System.Drawing.Size(200, 22);
            this.dtpThoiGian.TabIndex = 4;
            // 
            // numSoLuongToiDa
            // 
            this.numSoLuongToiDa.Location = new System.Drawing.Point(150, 220);
            this.numSoLuongToiDa.Name = "numSoLuongToiDa";
            this.numSoLuongToiDa.Size = new System.Drawing.Size(120, 22);
            this.numSoLuongToiDa.TabIndex = 5;
            // 
            // txbMoTa
            // 
            this.txbMoTa.Location = new System.Drawing.Point(150, 260);
            this.txbMoTa.Multiline = true;
            this.txbMoTa.Name = "txbMoTa";
            this.txbMoTa.Size = new System.Drawing.Size(200, 60);
            this.txbMoTa.TabIndex = 6;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(70, 340);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(200, 340);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTenTour
            // 
            this.lblTenTour.AutoSize = true;
            this.lblTenTour.Location = new System.Drawing.Point(13, 20);
            this.lblTenTour.Name = "lblTenTour";
            this.lblTenTour.Size = new System.Drawing.Size(62, 16);
            this.lblTenTour.TabIndex = 9;
            this.lblTenTour.Text = "Tên Tour";
            this.lblTenTour.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblLoaiTour
            // 
            this.lblLoaiTour.AutoSize = true;
            this.lblLoaiTour.Location = new System.Drawing.Point(13, 60);
            this.lblLoaiTour.Name = "lblLoaiTour";
            this.lblLoaiTour.Size = new System.Drawing.Size(64, 16);
            this.lblLoaiTour.TabIndex = 10;
            this.lblLoaiTour.Text = "Loại Tour";
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.Location = new System.Drawing.Point(13, 100);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(54, 16);
            this.lblGia.TabIndex = 11;
            this.lblGia.Text = "Mức giá";
            // 
            // lblPTVanChuyen
            // 
            this.lblPTVanChuyen.AutoSize = true;
            this.lblPTVanChuyen.Location = new System.Drawing.Point(13, 140);
            this.lblPTVanChuyen.Name = "lblPTVanChuyen";
            this.lblPTVanChuyen.Size = new System.Drawing.Size(77, 16);
            this.lblPTVanChuyen.TabIndex = 12;
            this.lblPTVanChuyen.Text = "Phương tiện";
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Location = new System.Drawing.Point(13, 180);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(63, 16);
            this.lblThoiGian.TabIndex = 13;
            this.lblThoiGian.Text = "Thời gian";
            // 
            // lblSoLuongToiDa
            // 
            this.lblSoLuongToiDa.AutoSize = true;
            this.lblSoLuongToiDa.Location = new System.Drawing.Point(13, 220);
            this.lblSoLuongToiDa.Name = "lblSoLuongToiDa";
            this.lblSoLuongToiDa.Size = new System.Drawing.Size(96, 16);
            this.lblSoLuongToiDa.TabIndex = 14;
            this.lblSoLuongToiDa.Text = "Số lượng tối đa";
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Location = new System.Drawing.Point(13, 260);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(40, 16);
            this.lblMoTa.TabIndex = 15;
            this.lblMoTa.Text = "Mô tả";
            // 
            // ThemTour
            // 
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblSoLuongToiDa);
            this.Controls.Add(this.lblThoiGian);
            this.Controls.Add(this.lblPTVanChuyen);
            this.Controls.Add(this.lblGia);
            this.Controls.Add(this.lblLoaiTour);
            this.Controls.Add(this.lblTenTour);
            this.Controls.Add(this.txbTenTour);
            this.Controls.Add(this.cbLoaiTour);
            this.Controls.Add(this.txbGia);
            this.Controls.Add(this.cbPTVanChuyen);
            this.Controls.Add(this.dtpThoiGian);
            this.Controls.Add(this.numSoLuongToiDa);
            this.Controls.Add(this.txbMoTa);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "ThemTour";
            this.Text = "Thêm Tour Du Lịch";
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuongToiDa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label lblTenTour;
        private Label lblLoaiTour;
        private Label lblGia;
        private Label lblPTVanChuyen;
        private Label lblThoiGian;
        private Label lblSoLuongToiDa;
        private Label lblMoTa;
    }
}
