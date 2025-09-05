using BLL;
using DTO;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace GUI
{
    public partial class ThemLichTrinh: Form
    {
        private LichTrinhBLL lichTrinhBLL = new LichTrinhBLL(); 
        private DonDatTourBLL donDatTourBLL = new DonDatTourBLL();

        public ThemLichTrinh()
        {
            InitializeComponent();
            InitializeLichTrinhStatesComboBoxe();
            int newMaLichTrinh = lichTrinhBLL.GetNewMaSoLichTrinh();
            txbMaSoLichTrinh.Text = newMaLichTrinh.ToString();
        }
        private void InitializeLichTrinhStatesComboBoxe()
        {
            cbTrangThai.Items.AddRange(new string[] { "Đang thực hiện", "Hoàn thành", "Hủy" });
        }

        private void ThemLichTrinh_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txbMaChiTietDonDat.Text) || !int.TryParse(txbMaChiTietDonDat.Text, out int maChiTietDonDat))
            {
                MessageBox.Show("Mã chi tiết đơn đặt không hợp lệ.");
                return;
            }

            if (cbTrangThai.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái đơn!");
                return;
            }

            if (!decimal.TryParse(txbSoTienThanhToan.Text, out decimal soTienThanhToan) || soTienThanhToan <= 0)
            {
                MessageBox.Show("Số tiền thanh toán phải là số hợp lệ và lớn hơn 0.");
                return;
            }

            LichTrinhBLL lichTrinhBLL = new LichTrinhBLL();
            if (lichTrinhBLL.CheckLichTrinhExists(maChiTietDonDat))
            {
                MessageBox.Show("Đã tồn tại lịch trình cho mã chi tiết đơn đặt này.");
                return;
            }

            var lichTrinhDTO = new LichTrinhDTO
            {
                MaChiTietDonDat = maChiTietDonDat,
                TrangThai = cbTrangThai.SelectedItem?.ToString(),
                SoTienThanhToan = soTienThanhToan,
                GhiChu = txbGhiChu.Text
            };

            lichTrinhBLL.AddLichTrinh(lichTrinhDTO);

            MessageBox.Show("Thêm lịch trình thành công!");
            this.DialogResult = DialogResult.OK;
            this.Close(); 
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txbSoTienThanhToan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txbMaChiTietDonDat_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txbMaChiTietDonDat.Text, out int maChiTietDonDat))
            {
                DonDatTourBLL chiTietBLL = new DonDatTourBLL();
                var chiTiet = chiTietBLL.GetChiTietDonDat(maChiTietDonDat);

                if (chiTiet != null)
                {
                    txbSoTienThanhToan.Text = chiTiet.ThanhTien.ToString();
                }
                else
                {
                    txbSoTienThanhToan.Text = "0";
                    MessageBox.Show("Mã chi tiết đơn đặt không hợp lệ.");
                }
            }
            else
            {
                txbSoTienThanhToan.Text = "0";
            }
        }
    }
}
