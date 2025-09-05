using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClosedXML.Excel;
using DAL;
using DTO;

namespace DAL
{
    public class BaoCaoThongKeDAL
    {
        public List<(string,double)> getRevenueByMonths(int year) {
            List<(string,double)> thuNhapTheoThang = new List<(string, double)>
            {
                ("Jan", 0.0), ("Feb", 0.0), ("Mar", 0.0), ("Apr", 0.0),
                ("May", 0.0), ("Jun", 0.0), ("Jul", 0.0), ("Aug", 0.0),
                ("Sep", 0.0), ("Oct", 0.0), ("Nov", 0.0), ("Dec", 0.0)
            };

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
                    SELECT MONTH(ddt.NgayDat) AS Thang, SUM(lt.SoTienThanhToan) AS DoanhThu
                    FROM LichTrinh lt
                    JOIN ChiTietDonDat ctdd ON lt.MaChiTietDonDat = ctdd.MaChiTietDonDat
                    JOIN DonDatTour ddt ON ctdd.MaSoDonDat = ddt.MaSoDonDat
                    WHERE lt.TrangThai = N'Hoàn thành' and YEAR(ddt.NgayDat) = @year
                    GROUP BY MONTH(ddt.NgayDat)
                    ORDER BY MONTH(ddt.NgayDat)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@year", year);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int month = reader.GetInt32(0);
                    decimal revenue = reader.GetDecimal(1);

                    int index = month - 1;
                    thuNhapTheoThang[index] = (thuNhapTheoThang[index].Item1, (double)revenue);
                }
            }
            return thuNhapTheoThang;
        }

        public List<(string, double)> getRevenueByTypes()
        {
            List<(string, double)> thuNhapTheoLoai = new List<(string, double)>
            {
                ("Cao cấp", 0.0), ("Tiêu chuẩn", 0.0), ("Tiết Kiệm", 0.0)
            };

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
                    SELECT t.LoaiTour AS Loai, SUM(lt.SoTienThanhToan) AS DoanhThu
                    FROM LichTrinh lt
                    JOIN ChiTietDonDat ctdd ON lt.MaChiTietDonDat = ctdd.MaChiTietDonDat
                    JOIN DonDatTour ddt ON ctdd.MaSoDonDat = ddt.MaSoDonDat
                    JOIN Tour t ON ctdd.MaSoTour = t.MaSoTour
                    WHERE lt.TrangThai = N'Hoàn thành'
                    GROUP BY t.LoaiTour
                    ORDER BY CASE 
                        WHEN t.LoaiTour = N'Cao cấp' THEN 1
                        WHEN t.LoaiTour = N'Tiêu chuẩn' THEN 2
                        WHEN t.LoaiTour = N'Tiết kiệm' THEN 3
                     END";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string loaiTour = reader.GetString(0);
                    decimal revenue = reader.GetDecimal(1);

                    int index = -1;
                    switch (loaiTour)
                    {
                        case "Cao cấp":
                            index = 0;
                            break;
                        case "Tiêu chuẩn":
                            index = 1;
                            break;
                        case "Tiết kiệm":
                            index = 2;
                            break;
                        default:
                            index = -1;
                            break;
                    }

                    if (index >= 0)
                    {
                        thuNhapTheoLoai[index] = (thuNhapTheoLoai[index].Item1, (double)revenue);
                    }
                }
            }
            return thuNhapTheoLoai;
        }

        public List<(int, int, string)> getCompletedOrdersByTour()
        {
            List<(int, int, string)> soLuongTour = new List<(int, int, string)>();

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
                    SELECT t.MaSoTour,t.TenTour, COUNT(DISTINCT ddt.MaSoDonDat) AS SoDonHoanThanh
                    FROM Tour t
                    LEFT JOIN ChiTietDonDat ctdd ON ctdd.MaSoTour = t.MaSoTour
                    LEFT JOIN DonDatTour ddt ON ctdd.MaSoDonDat = ddt.MaSoDonDat
                    LEFT JOIN LichTrinh lt ON lt.MaChiTietDonDat = ctdd.MaChiTietDonDat AND lt.TrangThai = N'Hoàn thành'
                    GROUP BY t.MaSoTour, t.TenTour
                    ORDER BY t.MaSoTour";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int ma = reader.GetInt32(0);
                    int count = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                    string ten = reader.GetString(1);
                    soLuongTour.Add((ma,count,ten));
                }
            }
            return soLuongTour;
        }

        public (int TourCount, double Revenue) getTotalRevenue()
        {
            (int TourCount, double Revenue) doanhThu = (0, 0.0);
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
                    SELECT 
                    SUM(lt.SoTienThanhToan) AS TotalRevenue, COUNT(lt.MaChiTietDonDat) AS NumberOfCompletedTours
                    FROM LichTrinh lt
                    JOIN ChiTietDonDat ctdd ON lt.MaChiTietDonDat = ctdd.MaChiTietDonDat
                    JOIN DonDatTour ddt ON ctdd.MaSoDonDat = ddt.MaSoDonDat
                    WHERE lt.TrangThai = N'Hoàn thành'";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    doanhThu.TourCount = reader.GetInt32(1);
                    doanhThu.Revenue = reader.IsDBNull(0) ? 0.0 : (double)reader.GetDecimal(0);
                }
            }
            return doanhThu;
        }
    }
}
