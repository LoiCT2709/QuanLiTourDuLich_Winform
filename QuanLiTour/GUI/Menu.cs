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
    public partial class Menu : Form
    {
        private List<int> quyen;
        public Menu(List<int> quyen)
        {
            InitializeComponent();
            this.quyen = quyen;
            phanQuyen();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pbLogoNhom_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTour_Click(object sender, EventArgs e)
        {

        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {

        }

        private void btnMaximum_Click(object sender, EventArgs e)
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
        

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thoát ứng dụng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        //Hàm con:
        private void OpenChildForm(Form childForm)
        {
            // Xóa form cũ nếu có
            foreach (Control ctrl in pnlMain.Controls)
            {
                if (ctrl is Form form)
                {
                    form.Close();
                }
            }

            // Thiết lập form con bên trong pnlMain
            childForm.TopLevel = false;
            childForm.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(childForm);
            pnlMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {

        }

        private void btnTour_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLiDonDatTour());        
        }

        private void btnCustomer_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLiKH());
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLiTourDL());
        }


        private void btnSchedule_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLiLichTrinh());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn đăng xuất không?",
                    "Xác nhận đăng xuất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
            if (result == DialogResult.Yes)
            {
                DangNhap form = new DangNhap();
                this.Hide();
                form.ShowDialog();

            }
        }

        private void btnReport_Click_2(object sender, EventArgs e)
        {
            OpenChildForm(new BaoCaovaThongKe());
        }

        private void phanQuyen()
        {
            btnTour.Enabled = quyen.Contains(2);
            btnCustomer.Enabled = quyen.Contains(4);
            btnManageTourTicket.Enabled = quyen.Contains(3);
            btnSchedule.Enabled = quyen.Contains(5);
            btnReport.Enabled = quyen.Contains(6);
        }
    }
}
