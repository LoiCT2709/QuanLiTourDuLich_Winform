using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class SuaKH: Form
    {
        private KhachHangBLL khachHangBLL = new KhachHangBLL();
        public KhachHangDTO CurrentKH { get; set; }
        public SuaKH()
        {
            InitializeComponent();
        }

        // Phương thức để khởi tạo form với thông tin KH hiện tại
        public void LoadCusomterData(KhachHangDTO khachHang)
        {
            CurrentKH = khachHang;
            txbHoTenKH.Text = khachHang.HoTen;
            txbSoDienThoai.Text = khachHang.SoDienThoai;
            txbEmail.Text = khachHang.Email;
            txbDiaChi.Text = khachHang.DiaChi;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            KhachHangDTO updateKH = new KhachHangDTO
            {
                MaSoKH = CurrentKH.MaSoKH,
                HoTen = txbHoTenKH.Text,
                SoDienThoai = txbSoDienThoai.Text,
                Email = txbEmail.Text,
                DiaChi = txbDiaChi.Text,
            };
            
            if (khachHangBLL.UpdateCustomer(updateKH))
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Cập nhật khách hàng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (khachHangBLL.UpdateCheckSDTKhachHangExists(CurrentKH.MaSoKH, txbSoDienThoai.Text))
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

            if (khachHangBLL.UpdateCheckEmailKhachHangExists(CurrentKH.MaSoKH, txbEmail.Text))
            {
                MessageBox.Show("Email đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbEmail.Focus();
                return false;
            }

            return true;
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
