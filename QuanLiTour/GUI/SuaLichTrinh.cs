using BLL;
using DTO;
using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class SuaLichTrinh : Form
    {
        public SuaLichTrinh()
        {
            InitializeComponent();
            InitializeLichTrinhStatesComboBoxe();
        }
        private void InitializeLichTrinhStatesComboBoxe()
        {
            cbTrangThai.Items.AddRange(new string[] { "Đang thực hiện", "Hoàn thành", "Hủy" });
        }

        public void LoadLichTrinhData(int maSoLichTrinh)
        {
            LichTrinhBLL lichTrinhBLL = new LichTrinhBLL();
            var lichTrinh = lichTrinhBLL.GetLichTrinh(maSoLichTrinh);

            if (lichTrinh != null)
            {
                txbMaSoLichTrinh.Text = lichTrinh.MaSoLichTrinh.ToString();
                txbMaChiTietDonDat.Text = lichTrinh.MaChiTietDonDat.ToString();
                cbTrangThai.SelectedItem = lichTrinh.TrangThai;
                txbSoTienThanhToan.Text = lichTrinh.SoTienThanhToan.ToString();
                txbGhiChu.Text = lichTrinh.GhiChu;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var lichTrinhDTO = new LichTrinhDTO
            {
                MaSoLichTrinh = int.Parse(txbMaSoLichTrinh.Text),
                MaChiTietDonDat = int.Parse(txbMaChiTietDonDat.Text),
                TrangThai = cbTrangThai.SelectedItem.ToString(),
                SoTienThanhToan = decimal.Parse(txbSoTienThanhToan.Text), 
                GhiChu = txbGhiChu.Text
            };

            LichTrinhBLL lichTrinhBLL = new LichTrinhBLL();
            lichTrinhBLL.UpdateLichTrinh(lichTrinhDTO);
            MessageBox.Show("Cập nhật lịch trình thành công!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
