using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TourDTO
    {
        public int MaSoTour { get; set; }
        public string TenTour { get; set; }
        public string LoaiTour { get; set; } 
        public decimal Gia { get; set; }
        public string PTVanChuyen { get; set; } 
        public DateTime? ThoiGian { get; set; }
        public int SoLuongToiDa { get; set; }
        public int SoLuongDaDat { get; set; }
        public string MoTa { get; set; }

        //Constructor
        public TourDTO() { }

        //Constructor có tham số:
        public TourDTO(int maSoTour, string tenTour, string loaiTour, decimal gia, string ptVanChuyen, DateTime? thoiGian, int soLuongToiDa, int soLuongDaDat, string moTa)
        {
            MaSoTour = maSoTour;
            TenTour = tenTour;
            LoaiTour = loaiTour;
            Gia = gia;
            PTVanChuyen = ptVanChuyen;
            ThoiGian = thoiGian;
            SoLuongToiDa = soLuongToiDa;
            SoLuongDaDat = soLuongDaDat;
            MoTa = moTa;
        }
    }
}

