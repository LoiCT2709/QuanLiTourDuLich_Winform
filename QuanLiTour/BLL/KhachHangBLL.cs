using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClosedXML.Excel;
using DAL;
using DTO;

namespace BLL
{
    public class KhachHangBLL
    {
        private KhachHangDAL khachHangDAL = new KhachHangDAL();
        private TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public List<KhachHangDTO> GetAllCustomers()
        {
            return khachHangDAL.GetAllCustomers();
        }

        public List<KhachHangDTO> SearchCustomers(string searchTerm)
        {
            List<KhachHangDTO> customers = new List<KhachHangDTO>();
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                string query;
                SqlCommand command = new SqlCommand();
                command.Connection = conn;

                if (long.TryParse(searchTerm, out long phoneNumber))  
                {
                    query = "SELECT * FROM KhachHang WHERE SoDienThoai LIKE @SoDienThoai";
                    command.Parameters.AddWithValue("@SoDienThoai", "%" + searchTerm + "%");
                }
                else
                {
                    query = "SELECT * FROM KhachHang WHERE HoTen LIKE @HoTen OR DiaChi LIKE @DiaChi";
                    command.Parameters.AddWithValue("@HoTen", "%" + searchTerm + "%");
                    command.Parameters.AddWithValue("@DiaChi", "%" + searchTerm + "%");
                }

                command.CommandText = query;
                conn.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new KhachHangDTO
                        {
                            MaSoKH = (int)reader["MaSoKH"],
                            HoTen = reader["HoTen"].ToString(),
                            SoDienThoai = reader["SoDienThoai"].ToString(),
                            Email = reader["Email"].ToString(),
                            DiaChi = reader["DiaChi"].ToString()
                        });
                    }
                }
            }
            return customers;
        }

        public bool AddCustomer(KhachHangDTO kh)
        {
            int maTK = taiKhoanDAL.CreateTaiKhoan(kh.HoTen);
            if (maTK == -1) return false; 

            kh.MaTK = maTK; 
            return khachHangDAL.AddCustomer(kh);
        }

        public bool CheckSDTKhachHangExists(string soDienThoai)
        {
            return khachHangDAL.CheckSDTKhachHangExists(soDienThoai);
        }

        public bool CheckEmailKhachHangExists(string email)
        {
            return khachHangDAL.CheckEmailKhachHangExists(email);
        }

        public bool UpdateCheckSDTKhachHangExists(int maSoKH, string soDienThoai)
        {
            return khachHangDAL.UpdateCheckSDTKhachHangExists(maSoKH, soDienThoai);
        }

        public bool UpdateCheckEmailKhachHangExists(int maSoKH, string email)
        {
            return khachHangDAL.UpdateCheckEmailKhachHangExists(maSoKH, email);
        }

        public bool UpdateCustomer(KhachHangDTO kh)
        {
            return khachHangDAL.UpdateCustomer(kh);
        }

        public bool DeleteCustomer(int maKH)
        {
            return khachHangDAL.DeleteCustomer(maKH);
        }

        public string GetNameKhachHang(int maKH)
        {
            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT HoTen FROM KhachHang WHERE MaSoKH = @MaSoKH";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSoKH", maKH);
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "Không tìm thấy";
                }
            }
        }

        public void ExportKhachHangToExcel(string filePath)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection conn = DbConnectionHelper.Connect())
            {
                conn.Open();
                string query = "SELECT * FROM KhachHang";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Khach Hang");
                worksheet.Cell(1, 1).InsertTable(dataTable);

                worksheet.Row(1).Style.Font.Bold = true;
                worksheet.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;

                workbook.SaveAs(filePath);
            }
        }
    }
}
