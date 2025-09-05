using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class TourDAL
    {
        private readonly DonDatTourDAL donDatTourDAL = new DonDatTourDAL();
        //Lấy danh sách tất cả các tour
        public List<TourDTO> GetAllTours()
        {
            List<TourDTO> tours = new List<TourDTO>();
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT * FROM Tour";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tours.Add(new TourDTO(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetDecimal(3),
                            reader.GetString(4),
                            reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5),
                            reader.GetInt32(6),
                            reader.GetInt32(7),
                            reader.IsDBNull(8) ? null : reader.GetString(8)
                        ));
                    }
                }
            }
            return tours;
        }

        //Thêm tour mới
        public bool AddTour(TourDTO tour)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "INSERT INTO Tour (TenTour, LoaiTour, Gia, PTVanChuyen, ThoiGian, SoLuongToiDa, SoLuongDaDat, MoTa) " +
                               "VALUES (@tenTour, @loaiTour, @gia, @ptVanChuyen, @thoiGian, @soLuongToiDa, @soLuongDaDat, @moTa)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tenTour", tour.TenTour);
                    cmd.Parameters.AddWithValue("@loaiTour", tour.LoaiTour);
                    cmd.Parameters.AddWithValue("@gia", tour.Gia);
                    cmd.Parameters.AddWithValue("@ptVanChuyen", tour.PTVanChuyen);
                    cmd.Parameters.AddWithValue("@thoiGian", (object)tour.ThoiGian ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@soLuongToiDa", tour.SoLuongToiDa);
                    cmd.Parameters.AddWithValue("@soLuongDaDat", tour.SoLuongDaDat);
                    cmd.Parameters.AddWithValue("@moTa", (object)tour.MoTa ?? DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        //Xóa tour
        public bool DeleteTour(int maSoTour)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();

                //string query = "DELETE FROM Tour WHERE MaSoTour = @maSoTour";
                //using (SqlCommand cmd = new SqlCommand(query, conn))
                //{
                //    cmd.Parameters.AddWithValue("@maSoTour", maSoTour);
                //    return cmd.ExecuteNonQuery() > 0;
                //}
                string getDonDatQuery = "SELECT DISTINCT MaSoDonDat FROM ChiTietDonDat WHERE MaSoTour = @maSoTour";
                List<int> maSoDonDatList = new List<int>();
                using (SqlCommand getDonDatCmd = new SqlCommand(getDonDatQuery, conn))
                {
                    getDonDatCmd.Parameters.AddWithValue("@maSoTour", maSoTour);
                    using (SqlDataReader reader = getDonDatCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            maSoDonDatList.Add(reader.GetInt32(reader.GetOrdinal("MaSoDonDat")));
                        }
                    }
                }

                foreach (int maSoDonDat in maSoDonDatList)
                {
                    bool deleted = donDatTourDAL.DeleteDonDatTour(maSoDonDat);
                    if (!deleted)
                    {
                        throw new Exception($"Failed to delete order with MaSoDonDat: {maSoDonDat}");
                    }
                }

                string deleteTourQuery = "DELETE FROM Tour WHERE MaSoTour = @maSoTour";
                using (SqlCommand deleteTourCmd = new SqlCommand(deleteTourQuery, conn))
                {
                    deleteTourCmd.Parameters.AddWithValue("@maSoTour", maSoTour);
                    int rowsAffected = deleteTourCmd.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
        }

        //Cập nhật tour
        public bool UpdateTour(TourDTO tour)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "UPDATE Tour SET TenTour = @TenTour, LoaiTour = @LoaiTour, Gia = @Gia, " +
                               "PTVanChuyen = @PTVanChuyen, ThoiGian = @ThoiGian, SoLuongToiDa = @SoLuongToiDa, " +
                               "MoTa = @MoTa WHERE MaSoTour = @MaSoTour";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSoTour", tour.MaSoTour);
                    cmd.Parameters.AddWithValue("@TenTour", tour.TenTour);
                    cmd.Parameters.AddWithValue("@LoaiTour", tour.LoaiTour);
                    cmd.Parameters.AddWithValue("@Gia", tour.Gia);
                    cmd.Parameters.AddWithValue("@PTVanChuyen", tour.PTVanChuyen);
                    cmd.Parameters.AddWithValue("@ThoiGian", tour.ThoiGian);
                    cmd.Parameters.AddWithValue("@SoLuongToiDa", tour.SoLuongToiDa);
                    cmd.Parameters.AddWithValue("@MoTa", tour.MoTa);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 
        public TourDTO GetTourById(int maSoTour)
        {
            TourDTO tour = null;

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT * FROM Tour WHERE MaSoTour = @MaSoTour";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSoTour", maSoTour);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tour = new TourDTO
                            {
                                MaSoTour = Convert.ToInt32(reader["MaSoTour"]),
                                TenTour = reader["TenTour"].ToString(),
                                Gia = Convert.ToDecimal(reader["Gia"]),
                                SoLuongToiDa = Convert.ToInt32(reader["SoLuongToiDa"]),
                                SoLuongDaDat = Convert.ToInt32(reader["SoLuongDaDat"]),
                            };
                        }
                    }
                }
            }
            return tour;
        }


        //Cập nhật số lượng tour đã đặt
        public void UpdateSoLuongDaDat(int maSoTour, int delta)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "UPDATE Tour SET SoLuongDaDat = SoLuongDaDat + @Delta WHERE MaSoTour = @MaSoTour";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Delta", delta);
                    cmd.Parameters.AddWithValue("@MaSoTour", maSoTour);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
