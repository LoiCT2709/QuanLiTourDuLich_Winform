using BLL;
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
    public partial class QuanLiDonDatTour : Form
    {
        private DonDatTourBLL donDatTourBLL = new DonDatTourBLL();
        public QuanLiDonDatTour()
        {
            InitializeComponent();
            dtpNgayDat.Value = DateTime.Now;
            dtpNgayDatChiTiet.Value = DateTime.Now;
            LoadDonDatTour();
        }

        private void LoadDonDatTour()
        {
            List<DonDatTourDTO> danhSach = donDatTourBLL.GetAllDonDatTour();
            dgvDonDatTour.DataSource = danhSach;
        }

        private void dgvDonDatTour_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            int? maSoDonDat = txtMaDon.Text.Trim().Length > 0 ? (int?)Convert.ToInt32(txtMaDon.Text.Trim()) : null;
            string hoTen = txtTenKH.Text.Trim();

            DateTime? ngayDat = null;

            if (dtpNgayDat.Value != dtpNgayDat.MinDate)
            {
                ngayDat = dtpNgayDat.Value.Date;
            }

            if (maSoDonDat.HasValue || !string.IsNullOrEmpty(hoTen) || ngayDat.HasValue)
            {
                var results = donDatTourBLL.SearchDonDatTour(maSoDonDat, hoTen, ngayDat);
                dgvDonDatTour.DataSource = results;
            }
            else
            {
                MessageBox.Show("Vui lòng nhập thông tin đơn đặt tour để tìm kiếm.");
            }
        }

        private void btnTaoDonMoi_Click(object sender, EventArgs e)
        {
            ThemDonDatTour addTourOrderForm = new ThemDonDatTour();
            if (addTourOrderForm.ShowDialog() == DialogResult.OK)
            {
                LoadDonDatTour();
            }
        }

        private void dtpNgayDat_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSuaDon_Click(object sender, EventArgs e)
        {
            if (dgvDonDatTour.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đơn đặt tour để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int maSoDon = Convert.ToInt32(dgvDonDatTour.CurrentRow.Cells["MaSoDonDat"].Value);
                SuaDonDatTour suaForm = new SuaDonDatTour();
                suaForm.LoadThongTin(maSoDon);
                if (suaForm.ShowDialog() == DialogResult.OK)
                {
                    LoadDonDatTour(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaDon_Click(object sender, EventArgs e)
        {
            if (dgvDonDatTour.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn đơn đặt tour để xóa!");
                return;
            }

            int maDon = Convert.ToInt32(dgvDonDatTour.SelectedRows[0].Cells["MaSoDonDat"].Value);

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa đơn đặt tour này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (donDatTourBLL.DeleteDonDatTour(maDon))
                {
                    MessageBox.Show("Xóa đơn đặt tour thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDonDatTour(); 
                }
                else
                {
                    MessageBox.Show("Xóa đơn đặt tour thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvDonDatTour.SelectedRows.Count > 0)
            {
                int maSoDonDat = Convert.ToInt32(dgvDonDatTour.SelectedRows[0].Cells["MaSoDonDat"].Value);

                XemChiTietDonDatTour formChiTiet = new XemChiTietDonDatTour(maSoDonDat);
                formChiTiet.ShowDialog();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một đơn đặt tour để xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
