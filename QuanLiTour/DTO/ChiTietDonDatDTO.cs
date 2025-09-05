using System;

public class DTO_ChiTietDonDat
{
    public int MaChiTietDonDat { get; set; }   // Mã chi tiết đơn
    public int MaSoDonDat { get; set; }        // Mã đơn đặt
    public int MaKH { get; set; }              // Mã khách hàng
    public string TenKH { get; set; }          // Tên khách hàng
    public DateTime NgayDat { get; set; }      // Ngày đặt
    public int SoLuongVe { get; set; }         // Số lượng vé
    public int MaSoTour { get; set; }          // Mã số tour
    public string TenTour { get; set; }        // Tên tour
    public decimal GiaMua { get; set; }        // Giá vé
    public string TrangThai { get; set; }      // Trạng thái đơn đặt tour

    // Tính tổng tiền (Số lượng vé * Giá vé)
    public decimal ThanhTien => SoLuongVe * GiaMua;

    public DTO_ChiTietDonDat() { }
}

