using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class LichTrinhDTO
    {
        public int MaSoLichTrinh { get; set; }
        public int MaChiTietDonDat { get; set; }
        public string TenKhachHang { get; set; }
        public string TenTour { get; set; }
        public int SoLuongVe { get; set; }
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; }
        public decimal? SoTienThanhToan { get; set; }
        public string GhiChu { get; set; }
    }

}
