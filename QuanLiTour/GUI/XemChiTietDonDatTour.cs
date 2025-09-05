using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BLL;

namespace GUI
{
    public partial class XemChiTietDonDatTour: Form
    {
        private readonly DonDatTourBLL donDatTourBLL = new DonDatTourBLL();
        private readonly KhachHangBLL khachHangBLL = new KhachHangBLL();
        private readonly NhanSuBLL nhanVienBLL = new NhanSuBLL();
        private List<ChiTietDonDatDTO> danhSachChiTietDat = new List<ChiTietDonDatDTO>();
        private DonDatTourDTO donDat;

        public XemChiTietDonDatTour(int maSoDonDat)
        {
            InitializeComponent();
            InitializedgvDSTour();
            donDat = donDatTourBLL.LayDonDatTourTheoMa(maSoDonDat);
            danhSachChiTietDat = donDatTourBLL.LayChiTietDonDatTour(maSoDonDat);
            this.Load += LoadThongTin;
        }

        private void InitializedgvDSTour()
        {
            dgvDSTour.Columns.Clear();
            dgvDSTour.Columns.Add("MaChiTietDonDat", "Mã Chi Tiết Đơn Đặt");
            dgvDSTour.Columns.Add("MaSoTour", "Mã Tour");
            dgvDSTour.Columns.Add("TenTour", "Tên Tour");
            dgvDSTour.Columns.Add("SoLuongVe", "Số Lượng");
            dgvDSTour.Columns.Add("Gia", "Giá");
            dgvDSTour.Columns.Add("ThanhTien", "Thành Tiền");
        }

        private void LoadThongTin(object sender, EventArgs e)
        {
            txbMaDon.Text = donDat.MaSoDonDat.ToString();
            txbTrangThai.Text = donDat.TrangThai;
            dtpNgayDat.Value = donDat.NgayDat;

            txbKhachHang.Text = khachHangBLL.GetNameKhachHang(donDat.MaSoKH);
            txbNhanVienPT.Text = donDat.MaNS.HasValue ? nhanVienBLL.GetNameNhanVien(donDat.MaNS.Value) : "Chưa phân công";

            // Debug kiểm tra dữ liệu
            //foreach (var ct in danhSachChiTietDat)
            //{
            //    Console.WriteLine($"Tour: {ct.TenTour}, SL: {ct.SoLuongVe}, Giá: {ct.GiaMua}, Thành tiền: {ct.ThanhTien}");
            //}

            dgvDSTour.AutoGenerateColumns = false;
            dgvDSTour.DataSource = null; 
            dgvDSTour.Rows.Clear();      
            foreach (var ct in danhSachChiTietDat)
            {
                dgvDSTour.Rows.Add(ct.MaChiTietDonDat, ct.MaSoTour, ct.TenTour, ct.SoLuongVe, ct.GiaMua, ct.ThanhTien);
            }

            decimal tongTien = danhSachChiTietDat.Sum(ct => ct.ThanhTien);
            txbTongThanhTien.Text = tongTien.ToString("N0") + " VND";
        }

    }
}
