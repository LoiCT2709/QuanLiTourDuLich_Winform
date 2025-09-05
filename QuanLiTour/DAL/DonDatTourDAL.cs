using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClosedXML.Excel;
using DAL;
using DTO;

namespace DAL
{
    public class DonDatTourDAL
    {
        // Lấy danh sách đơn đặt tour
        public List<DonDatTourDTO> GetAllDonDatTour()
        {
            List<DonDatTourDTO> danhSachDonDat = new List<DonDatTourDTO>();

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT * FROM DonDatTour";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DonDatTourDTO donDatTour = new DonDatTourDTO
                    {
                        MaSoDonDat = reader.GetInt32(0),
                        MaSoKH = reader.GetInt32(1),
                        NgayDat = reader.GetDateTime(2),
                        TrangThai = reader.GetString(3),
                        MaNS = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                        TongGiaTri = reader.GetDecimal(5)
                    };
                    danhSachDonDat.Add(donDatTour);
                }
            }

            return danhSachDonDat;
        }

        //Lấy mã số đơn đặt 
        public int GetNextMaSoDonDat()
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                SqlCommand cmd = new SqlCommand("GetNextMaSoDonDat", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // Thêm đơn đặt tour
        public bool AddDonDatTour(DonDatTourDTO donDatTour, List<ChiTietDonDatDTO> chiTietList)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Thêm vào bảng DonDatTour
                    string insertDonDatTour = @"INSERT INTO DonDatTour (MaSoKH, NgayDat, TrangThai, MaNS, TongGiaTri) 
                                            OUTPUT INSERTED.MaSoDonDat 
                                            VALUES (@MaSoKH, @NgayDat, @TrangThai, @MaNS, 0)";
                    SqlCommand cmd = new SqlCommand(insertDonDatTour, conn, transaction);
                    cmd.Parameters.AddWithValue("@MaSoKH", donDatTour.MaSoKH);
                    cmd.Parameters.AddWithValue("@NgayDat", donDatTour.NgayDat);
                    cmd.Parameters.AddWithValue("@TrangThai", donDatTour.TrangThai);
                    cmd.Parameters.AddWithValue("@MaNS", donDatTour.MaNS ?? (object)DBNull.Value);

                    int maSoDonDat = (int)cmd.ExecuteScalar();

                    // Thêm vào bảng ChiTietDonDat
                    foreach (var chiTiet in chiTietList)
                    {
                        string insertChiTiet = @"INSERT INTO ChiTietDonDat (MaSoDonDat, MaSoTour, SoLuongVe, GiaMua)
                                             VALUES (@MaSoDonDat, @MaSoTour, @SoLuongVe, @GiaMua)";
                        SqlCommand cmdChiTiet = new SqlCommand(insertChiTiet, conn, transaction);
                        cmdChiTiet.Parameters.AddWithValue("@MaSoDonDat", maSoDonDat);
                        cmdChiTiet.Parameters.AddWithValue("@MaSoTour", chiTiet.MaSoTour);
                        cmdChiTiet.Parameters.AddWithValue("@SoLuongVe", chiTiet.SoLuongVe);
                        cmdChiTiet.Parameters.AddWithValue("@GiaMua", chiTiet.GiaMua);
                        cmdChiTiet.ExecuteNonQuery();
                    }

                    // Gọi procedure tính tổng giá trị
                    SqlCommand cmdTongGia = new SqlCommand("TinhTongGiaTriDonDat", conn, transaction);
                    cmdTongGia.CommandType = CommandType.StoredProcedure;
                    cmdTongGia.Parameters.AddWithValue("@MaSoDonDat", maSoDonDat);
                    cmdTongGia.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Cập nhật đơn đặt tour
        public void UpdateDonDatTour(DonDatTourDTO don)
        {
            using (var conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Update DonDatTour
                        var cmd = new SqlCommand("UPDATE DonDatTour SET MaSoKH = @MaKH, NgayDat = @NgayDat, TrangThai = @TrangThai, MaNS = @MaNS, TongGiaTri = @TongGiaTri WHERE MaSoDonDat = @MaSoDonDat", conn, tran);
                        cmd.Parameters.AddWithValue("@MaKH", don.MaSoKH);
                        cmd.Parameters.AddWithValue("@NgayDat", don.NgayDat);
                        cmd.Parameters.AddWithValue("@TrangThai", don.TrangThai);
                        cmd.Parameters.AddWithValue("@MaNS", (object)don.MaNS ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TongGiaTri", don.TongGiaTri);
                        cmd.Parameters.AddWithValue("@MaSoDonDat", don.MaSoDonDat);
                        cmd.ExecuteNonQuery();

                        // Xóa hết chi tiết cũ
                        var cmdDelete = new SqlCommand("DELETE FROM ChiTietDonDat WHERE MaSoDonDat = @MaSoDonDat", conn, tran);
                        cmdDelete.Parameters.AddWithValue("@MaSoDonDat", don.MaSoDonDat);
                        cmdDelete.ExecuteNonQuery();

                        // Thêm lại chi tiết mới
                        foreach (var ct in don.ChiTietTours)
                        {
                            var cmdInsert = new SqlCommand("INSERT INTO ChiTietDonDat (MaSoDonDat, MaSoTour, SoLuongVe, GiaMua) VALUES (@MaSoDonDat, @MaSoTour, @SoLuongVe, @GiaMua)", conn, tran);
                            cmdInsert.Parameters.AddWithValue("@MaSoDonDat", don.MaSoDonDat);
                            cmdInsert.Parameters.AddWithValue("@MaSoTour", ct.MaSoTour);
                            cmdInsert.Parameters.AddWithValue("@SoLuongVe", ct.SoLuongVe);
                            cmdInsert.Parameters.AddWithValue("@GiaMua", ct.GiaMua);
                            cmdInsert.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public DonDatTourDTO LayDonDatTourTheoMa(int maSoDonDat)
        {
            DonDatTourDTO don = null;

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT * FROM DonDatTour WHERE MaSoDonDat = @MaSoDonDat";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSoDonDat", maSoDonDat);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            don = new DonDatTourDTO
                            {
                                MaSoDonDat = (int)reader["MaSoDonDat"],
                                MaSoKH = (int)reader["MaSoKH"],
                                NgayDat = Convert.ToDateTime(reader["NgayDat"]),
                                TrangThai = reader["TrangThai"].ToString(),
                                MaNS = reader["MaNS"] != DBNull.Value ? (int?)reader["MaNS"] : null,
                                TongGiaTri = Convert.ToDecimal(reader["TongGiaTri"])
                            };
                        }
                    }
                }
            }

            return don;
        }


        public List<ChiTietDonDatDTO> LayChiTietTheoMaDon(int maSoDonDat)
        {
            var list = new List<ChiTietDonDatDTO>();

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
                            SELECT ct.*, t.TenTour
                            FROM ChiTietDonDat ct
                            JOIN Tour t ON ct.MaSoTour = t.MaSoTour
                            WHERE ct.MaSoDonDat = @MaSoDonDat";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSoDonDat", maSoDonDat);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var ct = new ChiTietDonDatDTO
                            {
                                MaChiTietDonDat = (int)reader["MaChiTietDonDat"],
                                MaSoDonDat = (int)reader["MaSoDonDat"],
                                MaSoTour = (int)reader["MaSoTour"],
                                TenTour = reader["TenTour"].ToString(),
                                SoLuongVe = (int)reader["SoLuongVe"],
                                GiaMua = Convert.ToDecimal(reader["GiaMua"])
                            };
                            list.Add(ct);
                        }
                    }
                }
            }

            return list;
        }

        public ChiTietDonDatDTO GetChiTietDonDatByMaCT(int maChiTietDonDat)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = @"
            SELECT 
                ctd.MaChiTietDonDat,
                ctd.MaSoTour,
                t.TenTour,
                ctd.SoLuongVe,
                ctd.GiaMua
            FROM 
                ChiTietDonDat ctd
            JOIN 
                Tour t ON ctd.MaSoTour = t.MaSoTour
            WHERE 
                ctd.MaChiTietDonDat = @MaChiTietDonDat";

                using (var command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@MaChiTietDonDat", maChiTietDonDat);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ChiTietDonDatDTO
                            {
                                MaChiTietDonDat = (int)reader["MaChiTietDonDat"],
                                MaSoTour = (int)reader["MaSoTour"],
                                TenTour = reader["TenTour"].ToString(),
                                SoLuongVe = (int)reader["SoLuongVe"],
                                GiaMua = (decimal)reader["GiaMua"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        //Xóa đơn đặt tour
        public bool DeleteDonDatTour(int maDonDat)
        {
            var chiTiets = LayChiTietTheoMaDon(maDonDat);

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // Trả lại số lượng đã đặt cho mỗi tour
                    foreach (var ct in chiTiets)
                    {
                        string updateTour = "UPDATE Tour SET SoLuongDaDat = SoLuongDaDat - @sl WHERE MaSoTour = @maTour";
                        using (var cmd = new SqlCommand(updateTour, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@sl", ct.SoLuongVe);
                            cmd.Parameters.AddWithValue("@maTour", ct.MaSoTour);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    // Xóa lịch trình
                    foreach (var ct in chiTiets)
                    {
                        string deleteLichTrinh = "DELETE FROM LichTrinh WHERE MaChiTietDonDat = @maChiTiet";
                        using (var cmd = new SqlCommand(deleteLichTrinh, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@maChiTiet", ct.MaChiTietDonDat);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Xóa chi tiết đơn
                    using (var cmd = new SqlCommand("DELETE FROM ChiTietDonDat WHERE MaSoDonDat = @maDon", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@maDon", maDonDat);
                        cmd.ExecuteNonQuery();
                    }

                    // Xóa đơn
                    using (var cmd = new SqlCommand("DELETE FROM DonDatTour WHERE MaSoDonDat = @maDon", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@maDon", maDonDat);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    return false;
                }
            }
        }

        // Tìm kiếm đơn đặt tour
        public List<DonDatTourSearchDTO> SearchDonDatTour(int? maSoDonDat, string HoTen, DateTime? ngayDat)
        {
            List<DonDatTourSearchDTO> danhSachDonDatTour = new List<DonDatTourSearchDTO>();

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                string query = @"SELECT ddt.MaSoDonDat, kh.HoTen, ddt.NgayDat, ddt.TrangThai, ddt.TongGiaTri
                                 FROM DonDatTour ddt
                                 INNER JOIN KhachHang kh ON ddt.MaSoKH = kh.MaSoKH
                                 WHERE 1=1";

                SqlCommand command = new SqlCommand(query, conn);

                if (maSoDonDat.HasValue)
                {
                    query += " AND ddt.MaSoDonDat = @MaSoDonDat";
                    command.Parameters.AddWithValue("@MaSoDonDat", maSoDonDat.Value);
                }

                if (!string.IsNullOrEmpty(HoTen))
                {
                    query += " AND kh.HoTen LIKE @HoTen";
                    command.Parameters.AddWithValue("@HoTen", "%" + HoTen + "%");
                }

                if (ngayDat.HasValue)
                {
                    query += " AND CAST(ddt.NgayDat AS DATE) = @NgayDat";
                    command.Parameters.AddWithValue("@NgayDat", ngayDat.Value.Date);
                }

                command.CommandText = query;

                conn.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DonDatTourSearchDTO donDatTour = new DonDatTourSearchDTO
                        {
                            MaSoDonDat = (int)reader["MaSoDonDat"],
                            HoTen = reader["HoTen"].ToString(),
                            NgayDat = (DateTime)reader["NgayDat"],
                            TrangThai = reader["TrangThai"].ToString(),
                            TongGiaTri = (decimal)reader["TongGiaTri"]
                        };
                        danhSachDonDatTour.Add(donDatTour);
                    }
                }
            }

            return danhSachDonDatTour;
        }
    }

}
