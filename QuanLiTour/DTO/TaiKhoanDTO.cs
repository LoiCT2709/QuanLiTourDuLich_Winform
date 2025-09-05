using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TaiKhoanDTO
    {
        public int MaTK { get; set; }
        public string TenDangNhap { get; set; }

        public string MatKhau { get; set; }
        public string VaiTro {  get; set; }

        //Constructor
        public TaiKhoanDTO() { }
        //Constructor có tham số:
        public TaiKhoanDTO(int matk, string tendangnhap, string matkhau, string vaitro)
        {
            MaTK = matk;
            TenDangNhap = tendangnhap;
            MatKhau = matkhau;
            VaiTro = vaitro;

        }
    }
}
