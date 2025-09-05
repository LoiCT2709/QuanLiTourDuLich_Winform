using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class LichTrinhDAL
    {
        public List<LichTrinhDTO> GetAllLichTrinh()
        {
            List<LichTrinhDTO> list = new List<LichTrinhDTO>();
            string query = @"SELECT 
                            lt.MaSoLichTrinh,
                            lt.MaChiTietDonDat,
                            kh.HoTen AS TenKhachHang,
                            t.TenTour,
                            ctd.SoLuongVe,
                            dd.NgayDat,
                            lt.TrangThai,
                            lt.SoTienThanhToan,
                            lt.GhiChu
                         FROM LichTrinh lt
                         JOIN ChiTietDonDat ctd ON lt.MaChiTietDonDat = ctd.MaChiTietDonDat
                         JOIN DonDatTour dd ON ctd.MaSoDonDat = dd.MaSoDonDat
                         JOIN KhachHang kh ON dd.MaSoKH = kh.MaSoKH
                         JOIN Tour t ON ctd.MaSoTour = t.MaSoTour";

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new LichTrinhDTO
                    {
                        MaSoLichTrinh = (int)reader["MaSoLichTrinh"],
                        MaChiTietDonDat = (int)reader["MaChiTietDonDat"],
                        TenKhachHang = reader["TenKhachHang"].ToString(),
                        TenTour = reader["TenTour"].ToString(),
                        SoLuongVe = (int)reader["SoLuongVe"],
                        NgayDat = (DateTime)reader["NgayDat"],
                        TrangThai = reader["TrangThai"].ToString(),
                        SoTienThanhToan = reader["SoTienThanhToan"] == DBNull.Value ? null : (decimal?)reader["SoTienThanhToan"],
                        GhiChu = reader["GhiChu"].ToString()
                    });
                }
            }
            return list;
        }

        public List<LichTrinhDTO> SearchLichTrinh(string keyword)
        {
            List<LichTrinhDTO> list = new List<LichTrinhDTO>();
            string query = @"SELECT 
                        lt.MaSoLichTrinh,
                        lt.MaChiTietDonDat,
                        kh.HoTen AS TenKhachHang,
                        t.TenTour,
                        ctd.SoLuongVe,
                        dd.NgayDat,
                        lt.TrangThai,
                        lt.SoTienThanhToan,
                        lt.GhiChu
                     FROM LichTrinh lt
                     JOIN ChiTietDonDat ctd ON lt.MaChiTietDonDat = ctd.MaChiTietDonDat
                     JOIN DonDatTour dd ON ctd.MaSoDonDat = dd.MaSoDonDat
                     JOIN KhachHang kh ON dd.MaSoKH = kh.MaSoKH
                     JOIN Tour t ON ctd.MaSoTour = t.MaSoTour
                     WHERE lt.MaSoLichTrinh LIKE @keyword OR t.TenTour LIKE @keyword";


            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new LichTrinhDTO
                    {
                        MaSoLichTrinh = (int)reader["MaSoLichTrinh"],
                        MaChiTietDonDat = (int)reader["MaChiTietDonDat"],
                        TenKhachHang = reader["TenKhachHang"].ToString(),
                        TenTour = reader["TenTour"].ToString(),
                        SoLuongVe = (int)reader["SoLuongVe"],
                        NgayDat = (DateTime)reader["NgayDat"],
                        TrangThai = reader["TrangThai"].ToString(),
                        SoTienThanhToan = reader["SoTienThanhToan"] == DBNull.Value ? null : (decimal?)reader["SoTienThanhToan"],
                        GhiChu = reader["GhiChu"].ToString()
                    });
                }
            }
            return list;
        }

        public int GetLatestMaSoLichTrinh()
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT ISNULL(MAX(MaSoLichTrinh), 0) FROM LichTrinh";
                using (var command = new SqlCommand(query, conn))
                {
                    return (int)command.ExecuteScalar() + 1; 
                }
            }
        }

        public void AddLichTrinh(LichTrinhDTO lichTrinh)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "INSERT INTO LichTrinh (MaChiTietDonDat, TrangThai, SoTienThanhToan, GhiChu) VALUES (@MaChiTietDonDat, @TrangThai, @SoTienThanhToan, @GhiChu)";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@MaChiTietDonDat", lichTrinh.MaChiTietDonDat);
                    command.Parameters.AddWithValue("@TrangThai", lichTrinh.TrangThai);
                    command.Parameters.AddWithValue("@SoTienThanhToan", lichTrinh.SoTienThanhToan);
                    command.Parameters.AddWithValue("@GhiChu", lichTrinh.GhiChu);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateLichTrinh(LichTrinhDTO lichTrinh)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
                UPDATE LichTrinh
                SET MaChiTietDonDat = @MaChiTietDonDat,
                    TrangThai = @TrangThai,
                    SoTienThanhToan = @SoTienThanhToan,
                    GhiChu = @GhiChu
                WHERE MaSoLichTrinh = @MaSoLichTrinh";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@MaSoLichTrinh", lichTrinh.MaSoLichTrinh);
                    command.Parameters.AddWithValue("@MaChiTietDonDat", lichTrinh.MaChiTietDonDat);
                    command.Parameters.AddWithValue("@TrangThai", lichTrinh.TrangThai);
                    command.Parameters.AddWithValue("@SoTienThanhToan", lichTrinh.SoTienThanhToan);
                    command.Parameters.AddWithValue("@GhiChu", lichTrinh.GhiChu);
                    command.ExecuteNonQuery();
                }
            }
        }

        public LichTrinhDTO GetLichTrinhById(int maSoLichTrinh)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT * FROM LichTrinh WHERE MaSoLichTrinh = @MaSoLichTrinh";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@MaSoLichTrinh", maSoLichTrinh);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new LichTrinhDTO
                            {
                                MaSoLichTrinh = (int)reader["MaSoLichTrinh"],
                                MaChiTietDonDat = (int)reader["MaChiTietDonDat"],
                                TrangThai = reader["TrangThai"].ToString(),
                                SoTienThanhToan = (decimal)reader["SoTienThanhToan"],
                                GhiChu = reader["GhiChu"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void DeleteLichTrinh(int maSoLichTrinh)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "DELETE FROM LichTrinh WHERE MaSoLichTrinh = @MaSoLichTrinh";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@MaSoLichTrinh", maSoLichTrinh);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<LichTrinhDTO> GetLichTrinhByTrangThai(string trangThai)
        {
            var lichTrinhList = new List<LichTrinhDTO>();

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
                SELECT 
                    lt.MaSoLichTrinh,
                    ctd.MaChiTietDonDat,
                    kh.HoTen AS TenKhachHang,
                    t.TenTour,
                    ctd.SoLuongVe,
                    dt.NgayDat,
                    lt.TrangThai,
                    lt.SoTienThanhToan,
                    lt.GhiChu
                FROM 
                    LichTrinh lt
                JOIN 
                    ChiTietDonDat ctd ON lt.MaChiTietDonDat = ctd.MaChiTietDonDat
                JOIN 
                    DonDatTour dt ON ctd.MaSoDonDat = dt.MaSoDonDat
                JOIN 
                    KhachHang kh ON dt.MaSoKH = kh.MaSoKH
                JOIN 
                    Tour t ON ctd.MaSoTour = t.MaSoTour
                WHERE lt.TrangThai = @TrangThai";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@TrangThai", trangThai);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lichTrinhList.Add(new LichTrinhDTO
                            {
                                MaSoLichTrinh = (int)reader["MaSoLichTrinh"],
                                MaChiTietDonDat = (int)reader["MaChiTietDonDat"],
                                TenKhachHang = reader["TenKhachHang"].ToString(),
                                TenTour = reader["TenTour"].ToString(),
                                SoLuongVe = (int)reader["SoLuongVe"],
                                NgayDat = (DateTime)reader["NgayDat"],
                                TrangThai = reader["TrangThai"].ToString(),
                                SoTienThanhToan = (decimal)reader["SoTienThanhToan"],
                                GhiChu = reader["GhiChu"].ToString()
                            });
                        }
                    }
                }
            }
            return lichTrinhList;
        }
    }
}
