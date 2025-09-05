using System;
using DTO;
using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class TaiKhoanBLL
    {
        private TaiKhoanDAL tkDAL = new TaiKhoanDAL();

        public string CheckLogin(TaiKhoanDTO taikhoan)
        {
            if (string.IsNullOrWhiteSpace(taikhoan.TenDangNhap))
            {
                return "required_tendangnhap";
            }
            if (string.IsNullOrWhiteSpace(taikhoan.MatKhau))
            {
                return "required_password";
            }

            return tkDAL.CheckLogin(taikhoan);
        }

        public List<int> GetQuyen(TaiKhoanDTO taiKhoan)
        {
            return tkDAL.GetQuyen(taiKhoan);
        }
    }
}
