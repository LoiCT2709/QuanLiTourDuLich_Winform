using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    partial class DangNhap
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DangNhap));
            this.panelTitleBar = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.gpDangNhap = new System.Windows.Forms.GroupBox();
            this.lblquenMK = new System.Windows.Forms.Label();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.txtMatkhau = new System.Windows.Forms.TextBox();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelTitleBar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.gpDangNhap.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTitleBar
            // 
            this.panelTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panelTitleBar.Controls.Add(this.btnClose);
            this.panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitleBar.Location = new System.Drawing.Point(0, 0);
            this.panelTitleBar.Name = "panelTitleBar";
            this.panelTitleBar.Size = new System.Drawing.Size(940, 40);
            this.panelTitleBar.TabIndex = 3;
            this.panelTitleBar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTitleBar_Paint);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(887, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(53, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panel1.Controls.Add(this.lblTieuDe);
            this.panel1.Controls.Add(this.gpDangNhap);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(940, 549);
            this.panel1.TabIndex = 4;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 30);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(940, 40);
            this.lblTieuDe.TabIndex = 5;
            this.lblTieuDe.Text = "Công ty du lịch MekongTour";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTieuDe.Click += new System.EventHandler(this.lblTieuDe_Click_1);
            // 
            // gpDangNhap
            // 
            this.gpDangNhap.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gpDangNhap.BackColor = System.Drawing.Color.White;
            this.gpDangNhap.Controls.Add(this.label1);
            this.gpDangNhap.Controls.Add(this.lblquenMK);
            this.gpDangNhap.Controls.Add(this.btnDangNhap);
            this.gpDangNhap.Controls.Add(this.txtMatkhau);
            this.gpDangNhap.Controls.Add(this.txtTenDangNhap);
            this.gpDangNhap.Controls.Add(this.lblMatKhau);
            this.gpDangNhap.Controls.Add(this.lblTenDangNhap);
            this.gpDangNhap.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.gpDangNhap.Location = new System.Drawing.Point(300, 100);
            this.gpDangNhap.Name = "gpDangNhap";
            this.gpDangNhap.Size = new System.Drawing.Size(550, 350);
            this.gpDangNhap.TabIndex = 4;
            this.gpDangNhap.TabStop = false;
            this.gpDangNhap.Text = "Đăng nhập";
            this.gpDangNhap.Enter += new System.EventHandler(this.gpDangNhap_Enter_1);
            // 
            // lblquenMK
            // 
            this.lblquenMK.AutoSize = true;
            this.lblquenMK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblquenMK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblquenMK.Location = new System.Drawing.Point(154, 214);
            this.lblquenMK.Name = "lblquenMK";
            this.lblquenMK.Size = new System.Drawing.Size(124, 21);
            this.lblquenMK.TabIndex = 6;
            this.lblquenMK.Text = "Quên mật khẩu?";
            this.lblquenMK.MouseEnter += new System.EventHandler(this.lblquenMK_MouseEnter);
            this.lblquenMK.MouseLeave += new System.EventHandler(this.lblquenMK_MouseLeave);
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Location = new System.Drawing.Point(358, 214);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(150, 40);
            this.btnDangNhap.TabIndex = 4;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            this.btnDangNhap.MouseEnter += new System.EventHandler(this.btnDangNhap_MouseEnter);
            this.btnDangNhap.MouseLeave += new System.EventHandler(this.btnDangNhap_MouseLeave);
            // 
            // txtMatkhau
            // 
            this.txtMatkhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatkhau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatkhau.Location = new System.Drawing.Point(158, 154);
            this.txtMatkhau.Name = "txtMatkhau";
            this.txtMatkhau.PasswordChar = '•';
            this.txtMatkhau.Size = new System.Drawing.Size(350, 27);
            this.txtMatkhau.TabIndex = 3;
            this.txtMatkhau.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(158, 84);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(350, 27);
            this.txtTenDangNhap.TabIndex = 2;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblMatKhau.Location = new System.Drawing.Point(38, 159);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(70, 20);
            this.lblMatKhau.TabIndex = 1;
            this.lblMatKhau.Text = "Mật khẩu";
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTenDangNhap.Location = new System.Drawing.Point(38, 89);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(107, 20);
            this.lblTenDangNhap.TabIndex = 0;
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Location = new System.Drawing.Point(50, 100);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(230, 350);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(3, 16);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(224, 331);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.label1.Location = new System.Drawing.Point(154, 259);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(286, 21);
            this.label1.TabIndex = 7;
            this.label1.Text = "Nếu chưa có tài khoản vui lòng đăng kí?";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // DangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(940, 589);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelTitleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - MekongTour";
            this.Load += new System.EventHandler(this.DangNhap_Load);
            this.Resize += new System.EventHandler(this.DangNhap_Resize);
            this.panelTitleBar.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.gpDangNhap.ResumeLayout(false);
            this.gpDangNhap.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        // Thêm các sự kiện Hover
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); // #E74C3C
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(44, 62, 80); // #2C3E50
        }

        private void btnDangNhap_MouseEnter(object sender, EventArgs e)
        {
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(33, 147, 81); // #219351
        }

        private void btnDangNhap_MouseLeave(object sender, EventArgs e)
        {
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(44, 62, 80); // #2C3E50
        }

        private void lblquenMK_MouseEnter(object sender, EventArgs e)
        {
            this.lblquenMK.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185); // #2980B9
            this.lblquenMK.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Underline);
        }

        private void lblquenMK_MouseLeave(object sender, EventArgs e)
        {
            this.lblquenMK.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219); // #3498DB
            this.lblquenMK.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        }
        #endregion
        private Panel panelTitleBar;
        private Button btnClose;
        private Panel panel1;
        private Label lblTieuDe;
        private GroupBox gpDangNhap;
        private Label lblquenMK;
        private Button btnDangNhap;
        private TextBox txtMatkhau;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private Label lblTenDangNhap;
        private GroupBox groupBox1;
        private PictureBox pictureBox1;
        private ImageList imageList1;
        private Label label1;
    }
}