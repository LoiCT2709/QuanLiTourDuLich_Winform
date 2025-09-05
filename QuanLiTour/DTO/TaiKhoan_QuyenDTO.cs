using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public  class TaiKhoan_QuyenDTO
    {
        public int MaTK {  get; set; }
        public int MaQuyen {  get; set; }

        //Constructor mặc định:
        public TaiKhoan_QuyenDTO() { }

        //Constructor có tham số:
        public TaiKhoan_QuyenDTO(int matk, int maquyen)
        {
            MaTK = matk;
            MaQuyen = maquyen;
        }
    }
}
