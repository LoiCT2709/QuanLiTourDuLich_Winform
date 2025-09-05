using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
using System.Data.SqlClient;

namespace BLL
{
    public class NhanSuBLL
    {
        private NhanSuDAL nhanSuDAL = new NhanSuDAL();

        public List<NhanSuDTO> GetAllStaffs()
        {
            return nhanSuDAL.GetAllStaffs();
        }

        public string GetNameNhanVien(int maNS)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT HoTen FROM NhanSu WHERE MaNS = @MaNS";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNS", maNS);
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "Không tìm thấy";
                }
            }
        }
    }
}
