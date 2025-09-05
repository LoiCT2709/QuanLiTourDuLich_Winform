using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class ThemDonDatTour : Form
    {
        private DonDatTourBLL donDatTourBLL = new DonDatTourBLL();    
        private KhachHangBLL khachHangBLL = new KhachHangBLL();
        private NhanSuBLL nhanSuBLL = new NhanSuBLL();
        private TourBLL tourBLL = new TourBLL();
        private List<KhachHangDTO> danhSachKhachHang;
        private List<NhanSuDTO> danhSachNhanSu;
        private List<TourDTO> danhSachTour;
        private List<ChiTietDonDatDTO> danhSachChiTietDat = new List<ChiTietDonDatDTO>();
        private bool daLuuDon = false;

        public ThemDonDatTour()
        {
            InitializeComponent();
            dtpNgayDat.Value = DateTime.Now;
            this.FormClosing += ThemDonDatTour_FormClosing;
            InitializeTourStatesComboBoxe();
            LoadKhachHang();
            LoadNhanSu();
            LoadTour();
            InitializedgvDSTour();
            dgvDSTour.CellClick += dgvDSTour_CellClick;

            txbMaDon.Text = donDatTourBLL.GetNextMaSoDonDat().ToString();

            cbKhachHang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbKhachHang.AutoCompleteSource = AutoCompleteSource.CustomSource;

            cbNhanVienPT.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbNhanVienPT.AutoCompleteSource = AutoCompleteSource.CustomSource;

            cbMaTour.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbMaTour.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void ThemDonDatTour_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!daLuuDon)
            {
                foreach (var ct in danhSachChiTietDat)
                {
                    tourBLL.UpdateSoLuongDaDat(ct.MaSoTour, -ct.SoLuongVe);
                }
            }
        }



        private void InitializeTourStatesComboBoxe()
        {
            cbTrangThai.Items.AddRange(new string[] { "Chờ xác nhận", "Đã xác nhận" });
        }

        private void LoadKhachHang()
        {
            danhSachKhachHang = khachHangBLL.GetAllCustomers();
            cbKhachHang.Items.Clear();

            AutoCompleteStringCollection autoTextKH = new AutoCompleteStringCollection();

            foreach (var kh in danhSachKhachHang)
            {
                string itemTextKH = $"{kh.MaSoKH} - {kh.HoTen}";
                cbKhachHang.Items.Add(itemTextKH);
                autoTextKH.Add(itemTextKH);
            }

            cbKhachHang.AutoCompleteCustomSource = autoTextKH;
        }

        private void LoadNhanSu()
        {
            danhSachNhanSu = nhanSuBLL.GetAllStaffs();
            cbNhanVienPT.Items.Clear();

            AutoCompleteStringCollection autoTextNS = new AutoCompleteStringCollection();

            foreach (var ns in danhSachNhanSu)
            {
                string itemTextNS = $"{ns.MaNS} - {ns.HoTen}";
                cbNhanVienPT.Items.Add(itemTextNS);
                autoTextNS.Add(itemTextNS);
            }

            cbNhanVienPT.AutoCompleteCustomSource = autoTextNS;
        }

        private void LoadTour()
        {
            danhSachTour = tourBLL.GetAllTours();
            cbMaTour.Items.Clear();

            AutoCompleteStringCollection autoTextTour = new AutoCompleteStringCollection();

            foreach (var tour in danhSachTour)
            {
                string itemTextNS = $"{tour.MaSoTour} - {tour.TenTour}";
                cbMaTour.Items.Add(itemTextNS);
                autoTextTour.Add(itemTextNS);
            }

            cbMaTour.AutoCompleteCustomSource = autoTextTour;
        }

        private void InitializedgvDSTour()
        {
            dgvDSTour.Columns.Clear();
            dgvDSTour.Columns.Add("MaSoTour", "Mã Tour");
            dgvDSTour.Columns.Add("TenTour", "Tên Tour");
            dgvDSTour.Columns.Add("SoLuongVe", "Số Lượng");
            dgvDSTour.Columns.Add("Gia", "Giá");
            dgvDSTour.Columns.Add("ThanhTien", "Thành Tiền");

            DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
            btnDelete.Name = "Xóa"; 
            btnDelete.Text = "Xóa";
            btnDelete.UseColumnTextForButtonValue = true;
            dgvDSTour.Columns.Add(btnDelete);
        }

        private void dgvDSTour_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvDSTour.Columns["Xóa"].Index && e.RowIndex >= 0)
            {
                int maTour = Convert.ToInt32(dgvDSTour.Rows[e.RowIndex].Cells["MaSoTour"].Value);
                int soLuong = Convert.ToInt32(dgvDSTour.Rows[e.RowIndex].Cells["SoLuongVe"].Value);

                tourBLL.UpdateSoLuongDaDat(maTour, -soLuong);

                danhSachChiTietDat.RemoveAll(x => x.MaSoTour == maTour);
                dgvDSTour.Rows.RemoveAt(e.RowIndex);

                CapNhatTongTien();
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ThemDonDatTour_Load(object sender, EventArgs e)
        {

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbKhachHang.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                return;
            }

            if (cbNhanVienPT.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên phụ trách!");
                return;
            }

            if (cbTrangThai.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái đơn!");
                return;
            }

            if (danhSachChiTietDat.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một tour!");
                return;
            }

            int maKH = int.Parse(cbKhachHang.SelectedItem.ToString().Split('-')[0].Trim());
            int maNS = int.Parse(cbNhanVienPT.SelectedItem.ToString().Split('-')[0].Trim());
            DateTime ngayDat = dtpNgayDat.Value;
            string trangThai = cbTrangThai.SelectedItem.ToString().Trim();

            decimal tongTien = danhSachChiTietDat.Sum(x => x.ThanhTien);

            DonDatTourDTO donDat = new DonDatTourDTO
            {
                MaSoKH = maKH,
                MaNS = maNS,
                NgayDat = ngayDat,
                TrangThai = trangThai,
                TongGiaTri = tongTien
            };

            bool thanhCong = donDatTourBLL.LuuDonDatTour(donDat, danhSachChiTietDat);

            if (thanhCong)
            {
                MessageBox.Show("Thêm đơn đặt tour thành công!");
                this.DialogResult = DialogResult.OK;
                daLuuDon = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lưu đơn đặt tour thất bại. Vui lòng thử lại!");
            }
        }




        private void cbKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbKhachHang.SelectedIndex >= 0)
            {
                string selected = cbKhachHang.SelectedItem.ToString();
                string maSoKH = selected.Split('-')[0].Trim();
                var kh = danhSachKhachHang.FirstOrDefault(x => x.MaSoKH.ToString() == maSoKH);
                if (kh != null)
                {

                }
            }
        }

        private void cbNhanVienPT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbNhanVienPT.SelectedIndex >= 0)
            {
                string selected = cbNhanVienPT.SelectedItem.ToString();
                string maNS = selected.Split('-')[0].Trim();
                var ns = danhSachNhanSu.FirstOrDefault(x => x.MaNS.ToString() == maNS);
                if (ns != null)
                {

                }
            }
        }

        private void cbMaTour_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbMaTour.SelectedIndex >= 0)
            {
                string selected = cbMaTour.SelectedItem.ToString();
                string maTour = selected.Split('-')[0].Trim();
                var tour = danhSachTour.FirstOrDefault(x => x.MaSoTour.ToString() == maTour);
                if (tour != null)
                {
                    txbGia.Text = tour.Gia.ToString("C", new CultureInfo("vi-VN"));
                }
            }
        }

        private void txbMaDon_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblThem_Click(object sender, EventArgs e)
        {
            if (cbMaTour.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn tour trong danh sách!");
                return;
            }

            if (!int.TryParse(numSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ lớn hơn 0!");
                return;
            }

            int maTour = int.Parse(cbMaTour.SelectedItem.ToString().Split('-')[0].Trim());

            if (danhSachChiTietDat.Any(x => x.MaSoTour == maTour))
            {
                MessageBox.Show("Tour này đã được thêm vào danh sách!");
                return;
            }

            var tour = tourBLL.GetTourById(maTour);

            if (tour != null)
            {
                int soLuongConLai = tour.SoLuongToiDa - tour.SoLuongDaDat;
                if (soLuong > soLuongConLai)
                {
                    MessageBox.Show($"Số lượng đặt vượt quá số lượng còn lại ({soLuongConLai}).");
                    return;
                }

                var chiTiet = new ChiTietDonDatDTO
                {
                    MaSoTour = tour.MaSoTour,
                    TenTour = tour.TenTour,
                    SoLuongVe = soLuong,
                    GiaMua = tour.Gia
                };

                tourBLL.UpdateSoLuongDaDat(tour.MaSoTour, +soLuong);
                danhSachChiTietDat.Add(chiTiet);

                dgvDSTour.Rows.Add(chiTiet.MaSoTour, chiTiet.TenTour, chiTiet.SoLuongVe,
                    chiTiet.GiaMua.ToString("C", new CultureInfo("vi-VN")),
                    chiTiet.ThanhTien.ToString("C", new CultureInfo("vi-VN")));

                CapNhatTongTien();
            }
        }


        private void CapNhatTongTien()
        {
            decimal tongThanhTien = 0;
            foreach (DataGridViewRow row in dgvDSTour.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null &&
                    decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), NumberStyles.Currency, new CultureInfo("vi-VN"), out decimal thanhTien))
                {
                    tongThanhTien += thanhTien;
                }
            }
            txbTongThanhTien.Text = tongThanhTien.ToString("C", new CultureInfo("vi-VN"));
        }

        private void cbTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
