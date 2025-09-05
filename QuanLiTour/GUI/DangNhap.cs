using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//Sử dụng dữ liệu
using DTO;
using BLL;
namespace GUI
{
    public partial class DangNhap : Form
    {
        TaiKhoanDTO taikhoan = new TaiKhoanDTO();
        TaiKhoanBLL TKBLL = new TaiKhoanBLL();
        public DangNhap()
        {
            InitializeComponent();
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {
           // this.FormBorderStyle = FormBorderStyle.None;

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

        //Thiết lập chức năng cho đóng cửa sổ

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {

                this.WindowState = FormWindowState.Normal;
            }
        }

        //Thiết lập chức năng cho Maximize
        private void btnClose_Click(object sender, EventArgs e)
        {
           
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thoát ứng dụng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void panelTitleBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gpDangNhap_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gpDangNhap_Enter_1(object sender, EventArgs e)
        {

        }
        private void DangNhap_Resize(object sender, EventArgs e)
        {
            // Căn giữa Panel theo chiều ngang
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;

            // Căn giữa Panel theo chiều dọc
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;

            // Đảm bảo Panel không bị đẩy lên trên quá cao
            if (panel1.Top < 80)
            {
                panel1.Top = 80; // Giữ khoảng cách tối thiểu từ trên xuống
            }
        }

        private void lblTenDangNhap_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            taikhoan.TenDangNhap = txtTenDangNhap.Text;
            taikhoan.MatKhau = txtMatkhau.Text;
            string getuser = TKBLL.CheckLogin(taikhoan); // Đổi Checklogin -> CheckLogin

            switch (getuser)
            {
                case "required_tendangnhap":
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!");
                    return;
                case "required_password":
                    MessageBox.Show("Mật khẩu không được bỏ trống!");
                    return;
                case "Tài khoản hoặc mật khẩu không chính xác":
                    MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác");
                    return;
            }
            MessageBox.Show("Đăng nhập thành công","Chúc mừng",MessageBoxButtons.OK,MessageBoxIcon.Information);
            List<int> quyen = TKBLL.GetQuyen(taikhoan);

            this.Hide();
            Menu mainform = new Menu(quyen);
            mainform.ShowDialog();
            this.Close();
        }

        private void lblTieuDe_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            DangKi formDangKy = new DangKi();
            formDangKy.ShowDialog(); // Mở dưới dạng cửa sổ modal
        }
    }
}
