namespace DTO
{
    public class KhachHangDTO
    {
        public int MaSoKH { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public int? MaTK { get; set; }  // Khóa ngoại đến tài khoản nếu có

        public KhachHangDTO() { }

        public KhachHangDTO(int maSoKH, string hoTen, string soDienThoai, string email, string diaChi, int? maTK)
        {
            MaSoKH = maSoKH;
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            Email = email;
            DiaChi = diaChi;
            MaTK = maTK;
        }
    }
}
