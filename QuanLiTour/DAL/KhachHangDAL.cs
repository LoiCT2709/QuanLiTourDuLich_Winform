using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class DAL_KhachHang
    {
        private readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["QuanLiTourDB"].ConnectionString;

        public List<KhachHangDTO> GetAllCustomers()
        {
            List<KhachHangDTO> ds = new List<KhachHangDTO>();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT MaSoKH, HoTen, SoDienThoai, Email, DiaChi, MaTK FROM KhachHang";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ds.Add(new KhachHangDTO
                    {
                        MaSoKH = reader.GetInt32(0),
                        HoTen = reader.GetString(1),
                        SoDienThoai = reader.GetString(2),
                        Email = reader.GetString(3),
                        DiaChi = reader.IsDBNull(4) ? null : reader.GetString(4),
                        MaTK = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                    });
                }
            }
            return ds;
        }

        public bool AddCustomer(KhachHangDTO kh)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "INSERT INTO KhachHang (HoTen, SoDienThoai, Email, DiaChi, MaTK) VALUES (@HoTen, @SoDienThoai, @Email, @DiaChi, @MaTK)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@HoTen", kh.HoTen);
                cmd.Parameters.AddWithValue("@SoDienThoai", kh.SoDienThoai);
                cmd.Parameters.AddWithValue("@Email", kh.Email);
                cmd.Parameters.AddWithValue("@DiaChi", (object)kh.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaTK", (object)kh.MaTK ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateCustomer(KhachHangDTO kh)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"UPDATE KhachHang SET HoTen = @HoTen, SoDienThoai = @SoDienThoai, Email = @Email, DiaChi = @DiaChi WHERE MaSoKH = @MaSoKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSoKH", kh.MaSoKH);
                cmd.Parameters.AddWithValue("@HoTen", kh.HoTen);
                cmd.Parameters.AddWithValue("@SoDienThoai", kh.SoDienThoai);
                cmd.Parameters.AddWithValue("@Email", kh.Email);
                cmd.Parameters.AddWithValue("@DiaChi", (object)kh.DiaChi ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteCustomer(int maSoKH)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "DELETE FROM KhachHang WHERE MaSoKH = @MaSoKH";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaSoKH", maSoKH);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<KhachHangDTO> SearchCustomers(string keyword)
        {
            List<KhachHangDTO> ds = new List<KhachHangDTO>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"SELECT MaSoKH, HoTen, SoDienThoai, Email, DiaChi, MaTK FROM KhachHang
                                 WHERE HoTen LIKE @keyword OR SoDienThoai LIKE @keyword OR Email LIKE @keyword";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ds.Add(new KhachHangDTO
                    {
                        MaSoKH = reader.GetInt32(0),
                        HoTen = reader.GetString(1),
                        SoDienThoai = reader.GetString(2),
                        Email = reader.GetString(3),
                        DiaChi = reader.IsDBNull(4) ? null : reader.GetString(4),
                        MaTK = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                    });
                }
            }
            return ds;
        }
    }
}
