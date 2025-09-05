using BLL;
using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class QuanLiLichTrinh : Form
    {
        private LichTrinhBLL lichTrinhBLL = new LichTrinhBLL();
        public QuanLiLichTrinh()
        {
            InitializeComponent();
            LoadLichTrinhList();
            InitializeLichTrinhStatesComboBoxe();
        }
        private void InitializeLichTrinhStatesComboBoxe()
        {
            cbTrangThaiLichTrinh.Items.AddRange(new string[] { "Đang thực hiện", "Hoàn thành", "Hủy" });
        }
        private void LoadLichTrinhList()
        {
            dgvLichTrinh.DataSource = lichTrinhBLL.GetAllLichTrinh();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txbSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập mã lịch trình hoặc tên tour cần tìm!");
                return;
            }

            var searchResults = lichTrinhBLL.SearchLichTrinh(keyword);
            dgvLichTrinh.DataSource = searchResults;
        }
         
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string trangThai = cbTrangThaiLichTrinh.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(trangThai))
            {
                LichTrinhBLL lichTrinhBLL = new LichTrinhBLL();
                var lichTrinhList = lichTrinhBLL.GetLichTrinhByTrangThai(trangThai);

                dgvLichTrinh.DataSource = lichTrinhList;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn trạng thái để lọc.");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ThemLichTrinh addLichTrinhForm = new ThemLichTrinh();
            if (addLichTrinhForm.ShowDialog() == DialogResult.OK)
            {
                LoadLichTrinhList();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvLichTrinh.SelectedRows.Count > 0)
            {
                int maSoLichTrinh = (int)dgvLichTrinh.SelectedRows[0].Cells["MaSoLichTrinh"].Value;

                SuaLichTrinh formCapNhat = new SuaLichTrinh();
                formCapNhat.LoadLichTrinhData(maSoLichTrinh);
                if (formCapNhat.ShowDialog() == DialogResult.OK)
                {
                    LoadLichTrinhList();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một lịch trình để sửa.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvLichTrinh.SelectedRows.Count > 0)
            {
                int maSoLichTrinh = (int)dgvLichTrinh.SelectedRows[0].Cells["MaSoLichTrinh"].Value;

                var result = MessageBox.Show("Bạn có chắc chắn muốn xóa lịch trình này?", "Xóa Lịch Trình", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    LichTrinhBLL lichTrinhBLL = new LichTrinhBLL();
                    lichTrinhBLL.DeleteLichTrinh(maSoLichTrinh);

                    MessageBox.Show("Xóa lịch trình thành công!");
                    LoadLichTrinhList();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một lịch trình để xóa.");
            }
        }
    }
}
