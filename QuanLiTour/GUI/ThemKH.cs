using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class ThemKH : Form
    {
        private KhachHangBLL khachHangBLL = new KhachHangBLL();

        public ThemKH()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            KhachHangDTO newKH = new KhachHangDTO
            {
                HoTen = txbHoTenKH.Text,
                SoDienThoai = txbSoDienThoai.Text,
                Email = txbEmail.Text,
                DiaChi = txbDiaChi.Text,
            };

            if (khachHangBLL.AddCustomer(newKH))
            {
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Thêm khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            // Kiểm tra họ và tên
            if (string.IsNullOrWhiteSpace(txbHoTenKH.Text))
            {
                MessageBox.Show("Họ và tên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbHoTenKH.Focus();
                return false;
            }

            // Kiểm tra số điện thoại
            if (string.IsNullOrWhiteSpace(txbSoDienThoai.Text))
            {
                MessageBox.Show("Số điện thoại không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbSoDienThoai.Focus();
                return false;
            }

            if (khachHangBLL.CheckSDTKhachHangExists(txbSoDienThoai.Text))
            {
                MessageBox.Show("Số điện thoại đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbSoDienThoai.Focus();
                return false;
            }

            // Kiểm tra email
            if (string.IsNullOrWhiteSpace(txbEmail.Text) || !txbEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbEmail.Focus();
                return false;
            }

            if (khachHangBLL.CheckEmailKhachHangExists(txbEmail.Text))
            {
                MessageBox.Show("Email đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbEmail.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
