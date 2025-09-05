using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class TaiKhoanDAL
    {
        public string CheckLogin(TaiKhoanDTO taikhoan)
        {
            string user = null;

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand("proc_login", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@tendangnhap", taikhoan.TenDangNhap);
                    command.Parameters.AddWithValue("@matkhau", taikhoan.MatKhau);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = reader.GetString(0);
                        }
                        else
                        {
                            return "Tài khoản hoặc mật khẩu không chính xác";
                        }
                    }
                }
            }
            return user;
        }

        public int CreateTaiKhoan(string tenkhachhang)
        {
            // Truy vấn để thêm tài khoản mới
            int newTaiKhoanId;

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("CreateTaiKhoan", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HoTen", tenkhachhang);

                    // Thực hiện truy vấn và lấy ID tài khoản
                    newTaiKhoanId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            // Thêm quyền cho tài khoản mới
            AddQuyenForTaiKhoan(newTaiKhoanId, new[] { 1, 3 });

            return newTaiKhoanId;
        }

        private void AddQuyenForTaiKhoan(int taiKhoanId, int[] quyenIds)
        {
            // Truy vấn để thêm quyền cho tài khoản
            string query = "INSERT INTO TaiKhoan_Quyen (MaTK, MaQuyen) VALUES (@MaTK, @MaQuyen)";

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                foreach (var quyenId in quyenIds)
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTK", taiKhoanId);
                        cmd.Parameters.AddWithValue("@MaQuyen", quyenId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public List<int> GetQuyen(TaiKhoanDTO taikhoan)
        {
            List<int> quyen = new List<int>();

            string query = @"
                SELECT tq.MaQuyen
                FROM TaiKhoan_Quyen tq
                JOIN TaiKhoan tk ON tq.MaTK = tk.MaTK
                WHERE tk.TenDangNhap = @tendangnhap";
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@tendangnhap", taikhoan.TenDangNhap);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            quyen.Add(reader.GetInt32(0));
                        }
                    }
                }
            }
            return quyen;
        }
    }
}
