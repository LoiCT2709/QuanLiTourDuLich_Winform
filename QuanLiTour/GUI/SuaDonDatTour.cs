using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class SuaDonDatTour : Form
    {
        private DonDatTourDTO donHienTai;
        private DonDatTourBLL donDatTourBLL = new DonDatTourBLL();
        private KhachHangBLL khachHangBLL = new KhachHangBLL();
        private NhanSuBLL nhanSuBLL = new NhanSuBLL();
        private TourBLL tourBLL = new TourBLL();
        private List<KhachHangDTO> danhSachKhachHang;
        private List<NhanSuDTO> danhSachNhanSu;
        private List<TourDTO> danhSachTour;
        private List<ChiTietDonDatDTO> danhSachChiTietDat = new List<ChiTietDonDatDTO>();
        private List<ChiTietDonDatDTO> danhSachChiTietDat_preserve = new List<ChiTietDonDatDTO>();
        private bool daLuuDon = false;

        public SuaDonDatTour()
        {
            InitializeComponent();
            this.FormClosing += SuaDonDatTour_FormClosing;
            InitializeTourStatesComboBoxe();
            LoadKhachHang();
            LoadNhanSu();
            LoadTour();
            InitializedgvDSTour();
            dgvDSTour.CellClick += dgvDSTour_CellClick;

            cbKhachHang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbKhachHang.AutoCompleteSource = AutoCompleteSource.CustomSource;

            cbNhanVienPT.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbNhanVienPT.AutoCompleteSource = AutoCompleteSource.CustomSource;

            cbMaTour.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbMaTour.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void SuaDonDatTour_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!daLuuDon)
            {
                foreach (var ctNew in danhSachChiTietDat)
                {
                    var ctOld = danhSachChiTietDat_preserve.FirstOrDefault(x => x.MaSoTour == ctNew.MaSoTour);
                    if (ctOld == null)
                    {
                        tourBLL.UpdateSoLuongDaDat(ctNew.MaSoTour, -ctNew.SoLuongVe);
                    }
                    else if (ctNew.SoLuongVe != ctOld.SoLuongVe)
                    {
                        int delta = ctNew.SoLuongVe - ctOld.SoLuongVe;
                        tourBLL.UpdateSoLuongDaDat(ctNew.MaSoTour, -delta);
                    }
                }

                foreach (var ctOld in danhSachChiTietDat_preserve)
                {
                    var ctNew = danhSachChiTietDat.FirstOrDefault(x => x.MaSoTour == ctOld.MaSoTour);
                    if (ctNew == null)
                    {
                        tourBLL.UpdateSoLuongDaDat(ctOld.MaSoTour, ctOld.SoLuongVe); 
                    }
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

        private void cbTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        public void LoadThongTin(int maSoDonDat)
        {
            donHienTai = donDatTourBLL.LayDonDatTourTheoMa(maSoDonDat);
            danhSachChiTietDat = donDatTourBLL.LayChiTietDonDatTour(maSoDonDat);
            danhSachChiTietDat_preserve = danhSachChiTietDat
                .Select(x => new ChiTietDonDatDTO
                {
                    MaChiTietDonDat = x.MaChiTietDonDat,
                    MaSoTour = x.MaSoTour,
                    SoLuongVe = x.SoLuongVe,
                    GiaMua = x.GiaMua,
                    TenTour = x.TenTour
                }).ToList();

            txbMaDon.Text = donHienTai.MaSoDonDat.ToString();
            dtpNgayDat.Value = donHienTai.NgayDat;
            cbTrangThai.Text = donHienTai.TrangThai;

            var khItem = danhSachKhachHang.FirstOrDefault(x => x.MaSoKH == donHienTai.MaSoKH);
            if (khItem != null)
                cbKhachHang.SelectedItem = $"{khItem.MaSoKH} - {khItem.HoTen}";

            var nsItem = danhSachNhanSu.FirstOrDefault(x => x.MaNS == donHienTai.MaNS);
            if (nsItem != null)
                cbNhanVienPT.SelectedItem = $"{nsItem.MaNS} - {nsItem.HoTen}";

            HienThiChiTietDon();
            CapNhatTongTien();
        }
        private void HienThiChiTietDon()
        {
            dgvDSTour.Rows.Clear();
            foreach (var ct in danhSachChiTietDat)
            {
                dgvDSTour.Rows.Add(ct.MaSoTour, ct.TenTour, ct.SoLuongVe, ct.GiaMua, ct.ThanhTien);
            }
        }

        private void CapNhatTongTien()
        {
            decimal tong = danhSachChiTietDat.Sum(x => x.ThanhTien);
            txbTongThanhTien.Text = tong.ToString("C", new CultureInfo("vi-VN"));
        }

        private void numSoLuong_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txbGia_TextChanged(object sender, EventArgs e)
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

        private void txbTongThanhTien_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbKhachHang.SelectedIndex < 0 || cbNhanVienPT.SelectedIndex < 0 || cbTrangThai.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ thông tin khách hàng, nhân viên và trạng thái!");
                    return;
                }

                if (danhSachChiTietDat.Count == 0)
                {
                    MessageBox.Show("Vui lòng thêm ít nhất một tour!");
                    return;
                }

                string maKH = cbKhachHang.SelectedItem.ToString().Split('-')[0].Trim();
                string maNS = cbNhanVienPT.SelectedItem.ToString().Split('-')[0].Trim();

                donHienTai.MaSoKH = int.Parse(maKH);
                donHienTai.NgayDat = dtpNgayDat.Value;
                donHienTai.TrangThai = cbTrangThai.Text;
                donHienTai.MaNS = int.Parse(maNS);
                donHienTai.ChiTietTours = danhSachChiTietDat;
                donHienTai.TongGiaTri = danhSachChiTietDat.Sum(x => x.ThanhTien);

                donDatTourBLL.UpdateDonDatTour(donHienTai);

                daLuuDon = true;
                MessageBox.Show("Cập nhật đơn đặt tour thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu đơn đặt tour: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private int LayMaTuComboBox(ComboBox cb)
        {
            return int.Parse(cb.SelectedItem.ToString().Split('-')[0].Trim());
        }

        private void dgvDSTour_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
