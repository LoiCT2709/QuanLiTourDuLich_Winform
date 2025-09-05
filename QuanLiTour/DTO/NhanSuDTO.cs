using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class NhanSuDTO
    {
        public int MaNS { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string ChucVu { get; set; }
        public int? MaTK { get; set; }

        // Constructor
        public NhanSuDTO() { }

        //Constructor có tham số:
        public NhanSuDTO(int maNS, string hoTen, string soDienThoai, string email, string chucVu, int? maTK)
        {
            MaNS = maNS;
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            Email = email;
            ChucVu = chucVu;
            MaTK = maTK;
        }
    }
}

