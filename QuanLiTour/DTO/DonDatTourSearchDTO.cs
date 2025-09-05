using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DonDatTourSearchDTO
    {
        public int MaSoDonDat { get; set; }
        public string HoTen { get; set; }
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; }
        public decimal TongGiaTri { get; set; }

        public DonDatTourSearchDTO() { }

        public DonDatTourSearchDTO(int maSoDonDat, string tenKH, DateTime ngayDat, string trangThai, decimal tongGiaTri)
        {
            MaSoDonDat = maSoDonDat;
            HoTen = HoTen;
            NgayDat = ngayDat;
            TrangThai = trangThai;
            TongGiaTri = tongGiaTri;
        }
    }
}