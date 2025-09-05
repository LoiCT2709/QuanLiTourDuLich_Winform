using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GUI
{
    public partial class QuanLiTourDL : Form
    {
        private TourBLL tourBLL = new TourBLL();
        public QuanLiTourDL()
        {
            InitializeComponent();
            LoadTourList();
            InitializeFilterComboBoxes();
        }

        private void LoadTourList()
        {
            dgvOrderList.DataSource = tourBLL.GetAllTours();
        }

        private void InitializeFilterComboBoxes()
        {
            comboBoxTourType.Items.AddRange(new string[] { "Cao cấp", "Tiêu chuẩn", "Tiết kiệm" });
            comboBoxBudget.Items.AddRange(new string[] { "Dưới 5.000.000 VNĐ", "Từ 5.000.000 VNĐ đến 10.000.000 VNĐ", "Từ 10.000.000 VNĐ đến 20.000.000 VNĐ", "Trên 20.000.000 VNĐ"});
            comboBoxTransport.Items.AddRange(new string[] { "Máy bay", "Ô tô", "Xe khách", "Tàu hỏa", "Cáp treo", "Thuyền", "Tàu cao tốc", "Du thuyền" }); 
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void labelBudget_Click(object sender, EventArgs e)
        {

        }

        private void panelFilter_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void dgvOrderList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txbSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchResults = tourBLL.SearchTours(searchTerm);
                dgvOrderList.DataSource = searchResults;
            }
            else
            {
                MessageBox.Show("Vui lòng nhập mã hoặc tên tour để tìm kiếm.");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ThemTour addTourForm = new ThemTour();
            if (addTourForm.ShowDialog() == DialogResult.OK)
            {
                LoadTourList();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrderList.SelectedRows.Count > 0)
            {
                int maSoTour = Convert.ToInt32(dgvOrderList.SelectedRows[0].Cells[0].Value);
                if (tourBLL.DeleteTour(maSoTour))
                {
                    MessageBox.Show("Xóa tour thành công!");
                    LoadTourList();
                }
                else
                {
                    MessageBox.Show("Xóa tour thất bại!");
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrderList.SelectedRows.Count > 0)
            {
                int selectedRowIndex = dgvOrderList.SelectedRows[0].Index;
                TourDTO selectedTour = new TourDTO
                {
                    MaSoTour = (int)dgvOrderList.Rows[selectedRowIndex].Cells["MaSoTour"].Value,
                    TenTour = dgvOrderList.Rows[selectedRowIndex].Cells["TenTour"].Value.ToString(),
                    LoaiTour = dgvOrderList.Rows[selectedRowIndex].Cells["LoaiTour"].Value.ToString(),
                    Gia = (decimal)dgvOrderList.Rows[selectedRowIndex].Cells["Gia"].Value,
                    PTVanChuyen = dgvOrderList.Rows[selectedRowIndex].Cells["PTVanChuyen"].Value.ToString(),
                    ThoiGian = (DateTime)dgvOrderList.Rows[selectedRowIndex].Cells["ThoiGian"].Value,
                    SoLuongToiDa = (int)dgvOrderList.Rows[selectedRowIndex].Cells["SoLuongToiDa"].Value,
                    SoLuongDaDat = (int)dgvOrderList.Rows[selectedRowIndex].Cells["SoLuongDaDat"].Value,
                    MoTa = dgvOrderList.Rows[selectedRowIndex].Cells["MoTa"].Value.ToString()
                };

                SuaTour editTourForm = new SuaTour();
                editTourForm.LoadTourData(selectedTour); 
                if (editTourForm.ShowDialog() == DialogResult.OK)
                {
                    LoadTourList(); 
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một tour để chỉnh sửa.");
            }
        }

        private void comboBoxTourType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void comboBoxBudget_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void comboBoxTransport_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string loaiTour = comboBoxTourType.SelectedItem?.ToString();
            string budget = comboBoxBudget.SelectedItem?.ToString();
            string ptVanChuyen = comboBoxTransport.SelectedItem?.ToString();

            var filteredTours = tourBLL.FilterTours(loaiTour, budget, ptVanChuyen);
            dgvOrderList.DataSource = filteredTours;
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Chọn file Excel để import"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                List<string> errors = tourBLL.ImportToursFromExcel(filePath);

                if (errors.Count == 0)
                {
                    MessageBox.Show("Import dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTourList();
                }
                else
                {
                    MessageBox.Show($"Import xong với {errors.Count} lỗi:\n{string.Join("\n", errors)}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
