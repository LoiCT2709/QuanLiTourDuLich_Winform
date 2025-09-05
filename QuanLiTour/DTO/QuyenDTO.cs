using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class QuyenDTO
    {
        public int MaQuyen {  get; set; }
        public string TenQuyen { get; set; }

        //Constructor mặc định
        public QuyenDTO() { }
        //Constructor có tham số:
        public QuyenDTO(int maquyen, string tenquyen)
        {
            MaQuyen = maquyen;
            TenQuyen = tenquyen;

        }
    }
}
