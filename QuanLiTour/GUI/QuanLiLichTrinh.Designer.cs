using System.Windows.Forms;
using System.Drawing;

namespace GUI
{
    partial class QuanLiLichTrinh
    {
        private System.ComponentModel.IContainer components = null;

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
            this.labelTitle = new System.Windows.Forms.Label();
            this.dgvLichTrinh = new System.Windows.Forms.DataGridView();
            this.txbSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.cbTrangThaiLichTrinh = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiLichTrinh = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichTrinh)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.labelTitle.Location = new System.Drawing.Point(27, 25);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(249, 37);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Quản Lý Lịch Trình";
            // 
            // dgvLichTrinh
            // 
            this.dgvLichTrinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLichTrinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichTrinh.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichTrinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichTrinh.Location = new System.Drawing.Point(27, 123);
            this.dgvLichTrinh.Margin = new System.Windows.Forms.Padding(4);
            this.dgvLichTrinh.Name = "dgvLichTrinh";
            this.dgvLichTrinh.RowHeadersVisible = false;
            this.dgvLichTrinh.RowHeadersWidth = 51;
            this.dgvLichTrinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichTrinh.Size = new System.Drawing.Size(880, 492);
            this.dgvLichTrinh.TabIndex = 1;
            // 
            // txbSearch
            // 
            this.txbSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txbSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txbSearch.Location = new System.Drawing.Point(27, 74);
            this.txbSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txbSearch.Name = "txbSearch";
            this.txbSearch.Size = new System.Drawing.Size(466, 32);
            this.txbSearch.TabIndex = 2;
            this.txbSearch.Text = "Nhập mã lịch trình hoặc tên tour...";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(507, 74);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(200, 43);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "🔍 Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnSearch.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnSearch.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(933, 123);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(200, 43);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "➕ Thêm";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(933, 178);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(200, 43);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "✏ Sửa";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnEdit.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnEdit.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(933, 234);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(200, 43);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "❌ Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.MouseEnter += new System.EventHandler(this.btnDelete_MouseEnter);
            this.btnDelete.MouseLeave += new System.EventHandler(this.btnDelete_MouseLeave);
            // 
            // cbTrangThaiLichTrinh
            // 
            this.cbTrangThaiLichTrinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbTrangThaiLichTrinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrangThaiLichTrinh.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cbTrangThaiLichTrinh.FormattingEnabled = true;
            this.cbTrangThaiLichTrinh.Location = new System.Drawing.Point(933, 320);
            this.cbTrangThaiLichTrinh.Margin = new System.Windows.Forms.Padding(4);
            this.cbTrangThaiLichTrinh.Name = "cbTrangThaiLichTrinh";
            this.cbTrangThaiLichTrinh.Size = new System.Drawing.Size(199, 33);
            this.cbTrangThaiLichTrinh.TabIndex = 7;
            this.cbTrangThaiLichTrinh.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // lblTrangThaiLichTrinh
            // 
            this.lblTrangThaiLichTrinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTrangThaiLichTrinh.AutoSize = true;
            this.lblTrangThaiLichTrinh.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTrangThaiLichTrinh.Location = new System.Drawing.Point(933, 289);
            this.lblTrangThaiLichTrinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrangThaiLichTrinh.Name = "lblTrangThaiLichTrinh";
            this.lblTrangThaiLichTrinh.Size = new System.Drawing.Size(175, 25);
            this.lblTrangThaiLichTrinh.TabIndex = 8;
            this.lblTrangThaiLichTrinh.Text = "Lọc theo trạng thái:";
            // 
            // QuanLiLichTrinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1200, 677);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.dgvLichTrinh);
            this.Controls.Add(this.txbSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.cbTrangThaiLichTrinh);
            this.Controls.Add(this.lblTrangThaiLichTrinh);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QuanLiLichTrinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Lịch Trình";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichTrinh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.DataGridView dgvLichTrinh;
        private System.Windows.Forms.TextBox txbSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ComboBox cbTrangThaiLichTrinh;
        private System.Windows.Forms.Label lblTrangThaiLichTrinh;

        // Thêm các sự kiện Hover
        private void btn_MouseEnter(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == btnAdd)
                btn.BackColor = System.Drawing.Color.FromArgb(33, 147, 81); // #219351
            else if (btn == btnEdit || btn == btnSearch)
                btn.BackColor = System.Drawing.Color.FromArgb(41, 128, 185); // #2980B9
        }

        private void btn_MouseLeave(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == btnAdd)
                btn.BackColor = System.Drawing.Color.FromArgb(39, 174, 96); // #27AE60
            else if (btn == btnEdit || btn == btnSearch)
                btn.BackColor = System.Drawing.Color.FromArgb(52, 152, 219); // #3498DB
        }

        private void btnDelete_MouseEnter(object sender, System.EventArgs e)
        {
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(192, 57, 43); // #C0392B
        }

        private void btnDelete_MouseLeave(object sender, System.EventArgs e)
        {
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); // #E74C3C
        }
    }
}