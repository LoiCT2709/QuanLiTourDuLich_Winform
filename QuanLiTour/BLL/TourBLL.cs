using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class TourBLL
    {
        private TourDAL tourDAL = new TourDAL();

        // Lấy danh sách tất cả các tour
        public List<TourDTO> GetAllTours()
        {
            return tourDAL.GetAllTours();
        }

        // Lấy tour theo id
        public TourDTO GetTourById(int maSoTour)
        {
            return tourDAL.GetTourById(maSoTour);
        }

        // Thêm tour mới
        public bool AddTour(TourDTO tour)
        {
            if (string.IsNullOrEmpty(tour.TenTour) || tour.Gia <= 0 || tour.SoLuongToiDa <= 0)
                return false;  
            return tourDAL.AddTour(tour);
        }

        // Xóa tour
        public bool DeleteTour(int maSoTour)
        {
            return tourDAL.DeleteTour(maSoTour);
        }

        // Cập nhật tour
        public bool UpdateTour(TourDTO tour)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                string query = "UPDATE Tour SET TenTour = @TenTour, LoaiTour = @LoaiTour, Gia = @Gia, PTVanChuyen = @PTVanChuyen, ThoiGian = @ThoiGian, SoLuongToiDa = @SoLuongToiDa, MoTa = @MoTa WHERE MaSoTour = @MaSoTour";
                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@MaSoTour", tour.MaSoTour);
                    command.Parameters.AddWithValue("@TenTour", tour.TenTour);
                    command.Parameters.AddWithValue("@LoaiTour", tour.LoaiTour);
                    command.Parameters.AddWithValue("@Gia", tour.Gia);
                    command.Parameters.AddWithValue("@PTVanChuyen", tour.PTVanChuyen);
                    command.Parameters.AddWithValue("@ThoiGian", tour.ThoiGian);
                    command.Parameters.AddWithValue("@SoLuongToiDa", tour.SoLuongToiDa);
                    command.Parameters.AddWithValue("@MoTa", tour.MoTa);
                    conn.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0; 
                }
            }
        }

        //Cập nhật số lượng đã đặt trong bảng tour
        public void UpdateSoLuongDaDat(int maSoTour, int delta)
        {
            tourDAL.UpdateSoLuongDaDat(maSoTour, delta);
        }

        // Tìm kiếm tour
        public List<TourDTO> SearchTours(string searchTerm)
        {
            List<TourDTO> tours = new List<TourDTO>();
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                string query;
                SqlCommand command = new SqlCommand();
                command.Connection = conn;

                if (int.TryParse(searchTerm, out int tourId))
                {
                    query = "SELECT * FROM Tour WHERE MaSoTour = @MaSoTour";
                    command.Parameters.AddWithValue("@MaSoTour", tourId);
                }
                else
                {
                    query = "SELECT * FROM Tour WHERE TenTour LIKE @TenTour";
                    command.Parameters.AddWithValue("@TenTour", "%" + searchTerm + "%");
                }

                command.CommandText = query;
                conn.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tours.Add(new TourDTO
                        {
                            MaSoTour = (int)reader["MaSoTour"],
                            TenTour = reader["TenTour"].ToString(),
                            LoaiTour = reader["LoaiTour"].ToString(),
                            Gia = (decimal)reader["Gia"],
                            PTVanChuyen = reader["PTVanChuyen"].ToString(),
                            ThoiGian = (DateTime)reader["ThoiGian"],
                            SoLuongToiDa = (int)reader["SoLuongToiDa"],
                            SoLuongDaDat = (int)reader["SoLuongDaDat"],
                            MoTa = reader["MoTa"].ToString()
                        });
                    }
                }
            }
            return tours;
        }

        // Lọc tour 
        public List<TourDTO> FilterTours(string loaiTour, string budget, string ptVanChuyen)
        {
            List<TourDTO> tours = new List<TourDTO>();
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                string query = "SELECT * FROM Tour WHERE 1=1";
                SqlCommand command = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(loaiTour))
                {
                    query += " AND LoaiTour = @LoaiTour";
                    command.Parameters.AddWithValue("@LoaiTour", loaiTour);
                }

                if (!string.IsNullOrEmpty(budget))
                {
                    switch (budget)
                    {
                        case "Dưới 5.000.000 VNĐ":
                            query += " AND Gia < 5000000";
                            break;
                        case "Từ 5.000.000 VNĐ đến 10.000.000 VNĐ":
                            query += " AND Gia >= 5000000 AND Gia <= 10000000";
                            break;
                        case "Từ 10.000.000 VNĐ đến 20.000.000 VNĐ":
                            query += " AND Gia >= 10000000 AND Gia <= 20000000";
                            break;
                        case "Trên 20.000.000 VNĐ":
                            query += " AND Gia > 20000000";
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(ptVanChuyen))
                {
                    query += " AND PTVanChuyen = @PTVanChuyen";
                    command.Parameters.AddWithValue("@PTVanChuyen", ptVanChuyen);
                }

                command.CommandText = query;
                conn.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tours.Add(new TourDTO
                        {
                            MaSoTour = (int)reader["MaSoTour"],
                            TenTour = reader["TenTour"].ToString(),
                            LoaiTour = reader["LoaiTour"].ToString(),
                            Gia = (decimal)reader["Gia"],
                            PTVanChuyen = reader["PTVanChuyen"].ToString(),
                            ThoiGian = (DateTime)reader["ThoiGian"],
                            SoLuongToiDa = (int)reader["SoLuongToiDa"],
                            SoLuongDaDat = (int)reader["SoLuongDaDat"],
                            MoTa = reader["MoTa"].ToString()
                        });
                    }
                }
            }
            return tours;
        }

        //Import tour
        private bool IsValidTour(TourDTO tour, out string errorMessage)
        {
            errorMessage = "";

            if (string.IsNullOrEmpty(tour.TenTour))
            {
                errorMessage = "Tên Tour không được để trống.";
                return false;
            }

            if (string.IsNullOrEmpty(tour.LoaiTour) || !(tour.LoaiTour == "Cao cấp" || tour.LoaiTour == "Tiêu chuẩn" || tour.LoaiTour == "Tiết kiệm"))
            {
                errorMessage = "Loại Tour không hợp lệ. Chỉ chấp nhận: Cao cấp, Tiêu chuẩn, Tiết kiệm.";
                return false;
            }

            if (tour.Gia < 0)
            {
                errorMessage = "Giá phải lớn hơn hoặc bằng 0.";
                return false;
            }

            if (tour.SoLuongToiDa < 0 || tour.SoLuongDaDat < 0)
            {
                errorMessage = "Số lượng không được nhỏ hơn 0.";
                return false;
            }

            return true;
        }

        // Import danh sách Tour từ file Excel
        public List<string> ImportToursFromExcel(string filePath)
        {
            var errors = new List<string>();

            try
            {
                using (var workbook = new ClosedXML.Excel.XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1); 
                    var rows = worksheet.RowsUsed();

                    foreach (var row in rows.Skip(1)) 
                    {
                        var tour = new TourDTO
                        {
                            TenTour = row.Cell(1).GetValue<string>().Trim(),
                            LoaiTour = row.Cell(2).GetValue<string>().Trim(),
                            Gia = row.Cell(3).GetValue<decimal>(),
                            PTVanChuyen = row.Cell(4).GetValue<string>().Trim(),
                            ThoiGian = row.Cell(5).GetValue<DateTime?>(),
                            SoLuongToiDa = row.Cell(6).GetValue<int>(),
                            SoLuongDaDat = row.Cell(7).GetValue<int>(),
                            MoTa = row.Cell(8).GetValue<string>().Trim()
                        };

                        if (IsValidTour(tour, out string errorMessage))
                        {
                            tourDAL.AddTour(tour); 
                        }
                        else
                        {
                            errors.Add($"Dòng {row.RowNumber()}: {errorMessage}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Lỗi: {ex.Message}");
            }

            return errors; 
        }
    }
}