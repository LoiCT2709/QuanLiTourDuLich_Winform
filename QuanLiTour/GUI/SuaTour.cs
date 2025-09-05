using System;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class SuaTour : Form
    {
        private TourBLL tourBLL = new TourBLL();
        public TourDTO CurrentTour { get; set; } 

        public SuaTour()
        {
            InitializeComponent();
        }

        // Phương thức để khởi tạo form với thông tin tour hiện tại
        public void LoadTourData(TourDTO tour)
        {
            CurrentTour = tour;
            txbTenTour.Text = tour.TenTour;
            cbLoaiTour.SelectedItem = tour.LoaiTour;
            txbGia.Text = tour.Gia.ToString();
            cbPTVanChuyen.SelectedItem = tour.PTVanChuyen;
            dtpThoiGian.Value = (DateTime)tour.ThoiGian;
            numSoLuongToiDa.Value = tour.SoLuongToiDa;
            txbMoTa.Text = tour.MoTa;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            TourDTO updatedTour = new TourDTO
            {
                MaSoTour = CurrentTour.MaSoTour, 
                TenTour = txbTenTour.Text,
                LoaiTour = cbLoaiTour.SelectedItem?.ToString(),
                Gia = decimal.TryParse(txbGia.Text, out decimal gia) ? gia : 0,
                PTVanChuyen = cbPTVanChuyen.SelectedItem?.ToString(),
                ThoiGian = dtpThoiGian.Value,
                SoLuongToiDa = (int)numSoLuongToiDa.Value,
                SoLuongDaDat = CurrentTour.SoLuongDaDat, 
                MoTa = txbMoTa.Text
            };

            if (tourBLL.UpdateTour(updatedTour))
            {
                MessageBox.Show("Chỉnh sửa tour thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Chỉnh sửa tour thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void SuaTour_Load(object sender, EventArgs e)
        {

        }
    }
}