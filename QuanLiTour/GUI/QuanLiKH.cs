using BLL;
using DTO;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class QuanLiKH : Form
    {
        private KhachHangBLL khachHangBLL = new KhachHangBLL();

        public QuanLiKH()
        {
            InitializeComponent();
            LoadCustomerList();
        }

        private void LoadCustomerList()
        {
            dgvDanhSachKH.DataSource = khachHangBLL.GetAllCustomers();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridViewCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txbSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                var searchResults = khachHangBLL.SearchCustomers(searchTerm);
                dgvDanhSachKH.DataSource = searchResults;
            }
            else
            {
                MessageBox.Show("Vui lòng nhập mã khách hàng, số diện thoại hoặc tên email để tìm kiếm.");
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachKH.SelectedRows.Count > 0)
            {
                int selectedRowIndex = dgvDanhSachKH.SelectedRows[0].Index;
                KhachHangDTO selectedKH = new KhachHangDTO
                {
                    MaSoKH = (int)dgvDanhSachKH.Rows[selectedRowIndex].Cells["MaSoKH"].Value,
                    HoTen = dgvDanhSachKH.Rows[selectedRowIndex].Cells["HoTen"].Value.ToString(),
                    SoDienThoai = dgvDanhSachKH.Rows[selectedRowIndex].Cells["SoDienThoai"].Value.ToString(),
                    Email = dgvDanhSachKH.Rows[selectedRowIndex].Cells["Email"].Value.ToString(),
                    DiaChi = dgvDanhSachKH.Rows[selectedRowIndex].Cells["DiaChi"].Value.ToString()
                };

                SuaKH editKHForm = new SuaKH();
                editKHForm.LoadCusomterData(selectedKH);
                if (editKHForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomerList();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để chỉnh sửa.");
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachKH.SelectedRows.Count > 0)
            {
                int maSoKH = Convert.ToInt32(dgvDanhSachKH.SelectedRows[0].Cells[0].Value);
                if (khachHangBLL.DeleteCustomer(maSoKH))
                {
                    MessageBox.Show("Xóa khách hàng thành công!");
                    LoadCustomerList();
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thất bại!");
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ThemKH addCustiomerForm = new ThemKH();
            if (addCustiomerForm.ShowDialog() == DialogResult.OK)
            {
                LoadCustomerList();
            }
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\liem8\Downloads\KhachHang.xlsx"; 

                khachHangBLL.ExportKhachHangToExcel(filePath);

                MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
