using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class NhanSuDAL
    {
        // Lấy danh sách Nhân sự
        public List<NhanSuDTO> GetAllStaffs()
        {
            List<NhanSuDTO> staffs = new List<NhanSuDTO>();
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT * FROM NhanSu";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    staffs.Add(new NhanSuDTO
                    {
                        MaNS = reader.GetInt32(0),
                        HoTen = reader.GetString(1),
                        SoDienThoai = reader.GetString(2),
                        Email = reader.GetString(3),
                        ChucVu = reader.IsDBNull(4) ? null : reader.GetString(4),
                        MaTK = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                    });
                }
            }
            return staffs;
        }
    }
}
