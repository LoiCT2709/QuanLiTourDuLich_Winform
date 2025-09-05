using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DocumentFormat.OpenXml.Bibliography;
using DTO;

namespace BLL
{
    public class LichTrinhBLL
    {
        private LichTrinhDAL lichTrinhDAL = new LichTrinhDAL();

        public List<LichTrinhDTO> GetAllLichTrinh()
        {
            return lichTrinhDAL.GetAllLichTrinh();
        }
        public List<LichTrinhDTO> SearchLichTrinh(string keyword)
        {
            return lichTrinhDAL.SearchLichTrinh(keyword);
        }

        public int GetNewMaSoLichTrinh()
        {
            return lichTrinhDAL.GetLatestMaSoLichTrinh();
        }

        public void AddLichTrinh(LichTrinhDTO lichTrinh)
        {
            lichTrinhDAL.AddLichTrinh(lichTrinh);
        }

        public void UpdateLichTrinh(LichTrinhDTO lichTrinh)
        {
            lichTrinhDAL.UpdateLichTrinh(lichTrinh);
        }

        public LichTrinhDTO GetLichTrinh(int maSoLichTrinh)
        {
            return lichTrinhDAL.GetLichTrinhById(maSoLichTrinh);
        }

        public void DeleteLichTrinh(int maSoLichTrinh)
        {
            lichTrinhDAL.DeleteLichTrinh(maSoLichTrinh);
        }
        public List<LichTrinhDTO> GetLichTrinhByTrangThai(string trangThai)
        {
            return lichTrinhDAL.GetLichTrinhByTrangThai(trangThai);
        }

        public bool CheckLichTrinhExists(int maChiTietDonDat)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM LichTrinh WHERE MaChiTietDonDat = @maChiTiet";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@maChiTiet", maChiTietDonDat);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0; 
                }
            }
        }
    }
}
