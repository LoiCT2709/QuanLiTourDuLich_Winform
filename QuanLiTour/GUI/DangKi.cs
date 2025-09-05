using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class DangKi : Form
    {
        public DangKi()
        {
            InitializeComponent();
        }

        private void gpDangNhap_Enter(object sender, EventArgs e)
        {

        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnDangKi_Click(object sender, EventArgs e)
        {
            lblThongBao.ForeColor = Color.Red; // Màu đỏ cho lỗi
            lblThongBao.Text = ""; // Xóa thông báo cũ
            var bll = new KhachHangBLL();

            string hoTen = txtTenDangKi.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string email = txtEmail.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            // Kiểm tra rỗng
            // Kiểm tra rỗng
            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(email))
            {
                lblThongBao.Text = "Vui lòng nhập đầy đủ thông tin!";
                return;
            }
            // Kiểm tra định dạng email (tùy chọn)
            if (!email.Contains("@") || !email.Contains("."))
            {
                lblThongBao.Text = "Email không hợp lệ!";
                return;
            }
            // Kiểm tra trùng SĐT
            if (bll.CheckSDTKhachHangExists(sdt))
            {
                lblThongBao.Text = "Số điện thoại đã được sử dụng!";
                return;
            }
            // Kiểm tra trùng email
            if (bll.CheckEmailKhachHangExists(email))
            {
                lblThongBao.Text = "Email đã được sử dụng!";
                return;
            }
            // Tạo DTO và gọi BLL để thêm
            var kh = new KhachHangDTO
            {
                HoTen = hoTen,
                SoDienThoai = sdt,
                Email = email,
                DiaChi = diaChi
            };
            bool result = bll.AddCustomer(kh);
            if (result)
            {
                lblThongBao.ForeColor = Color.Green;
                lblThongBao.Text = "Đăng ký thành công!";
                ClearFields();
            }
            else
            {
                lblThongBao.Text = "Đăng ký thất bại. Vui lòng thử lại!";
            }
        }

        private void ClearFields()
        {
            txtTenDangKi.Text = "";
            txtSoDienThoai.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }
    }
}
