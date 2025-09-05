using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class ThemTour : Form
    {
        private TourBLL tourBLL = new TourBLL();

        public ThemTour()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            TourDTO newTour = new TourDTO
            {
                TenTour = txbTenTour.Text,
                LoaiTour = cbLoaiTour.SelectedItem?.ToString(),
                Gia = decimal.TryParse(txbGia.Text, out decimal gia) ? gia : 0,
                PTVanChuyen = cbPTVanChuyen.SelectedItem?.ToString(),
                ThoiGian = dtpThoiGian.Value,
                SoLuongToiDa = (int)numSoLuongToiDa.Value,
                SoLuongDaDat = 0,
                MoTa = txbMoTa.Text
            };

            if (tourBLL.AddTour(newTour))
            {
                MessageBox.Show("Thêm tour thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Thêm tour thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            // Kiểm tra tên tour
            if (string.IsNullOrWhiteSpace(txbTenTour.Text))
            {
                MessageBox.Show("Tên tour không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbTenTour.Focus();
                return false;
            }

            // Kiểm tra loại tour
            if (cbLoaiTour.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại tour!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLoaiTour.Focus();
                return false;
            }

            // Kiểm tra giá tour
            if (!decimal.TryParse(txbGia.Text, out decimal gia) || gia <= 0)
            {
                MessageBox.Show("Giá tour phải là số dương hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txbGia.Focus();
                return false;
            }

            // Kiểm tra phương tiện di chuyển
            if (cbPTVanChuyen.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phương tiện di chuyển!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbPTVanChuyen.Focus();
                return false;
            }

            // Kiểm tra số lượng tối đa
            if (numSoLuongToiDa.Value <= 0)
            {
                MessageBox.Show("Số lượng tối đa phải lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numSoLuongToiDa.Focus();
                return false;
            }

            return true; 
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cbLoaiTour_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbPTVanChuyen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
