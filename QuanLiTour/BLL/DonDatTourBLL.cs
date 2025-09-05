using System.Collections.Generic;
using System;
using DTO;
using DAL;
using System.Data.SqlClient;

public class DonDatTourBLL
{
    private DonDatTourDAL donDatTourDAL = new DonDatTourDAL();

    public List<DonDatTourDTO> GetAllDonDatTour()
    {
        return donDatTourDAL.GetAllDonDatTour();
    }

    public bool AddDonDatTour(DonDatTourDTO donDatTour, List<ChiTietDonDatDTO> chiTietList)
    {
        return donDatTourDAL.AddDonDatTour(donDatTour, chiTietList);
    }

    public List<DonDatTourSearchDTO> SearchDonDatTour(int? maSoDonDat, string HoTen, DateTime? ngayDat)
    {
        return donDatTourDAL.SearchDonDatTour(maSoDonDat, HoTen, ngayDat);
    }
    public int GetNextMaSoDonDat() => donDatTourDAL.GetNextMaSoDonDat();

    public bool LuuDonDatTour(DonDatTourDTO donDat, List<ChiTietDonDatDTO> chiTietList)
    {
        using (SqlConnection conn = DbConnectionHelper.Connect())
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                string queryDon = @"INSERT INTO DonDatTour (MaSoKH, NgayDat, TrangThai, MaNS, TongGiaTri) 
                                OUTPUT INSERTED.MaSoDonDat 
                                VALUES (@MaSoKH, @NgayDat, @TrangThai, @MaNS, @TongGiaTri)";
                SqlCommand cmd = new SqlCommand(queryDon, conn, transaction);
                cmd.Parameters.AddWithValue("@MaSoKH", donDat.MaSoKH);
                cmd.Parameters.AddWithValue("@NgayDat", donDat.NgayDat);
                cmd.Parameters.AddWithValue("@TrangThai", donDat.TrangThai);
                cmd.Parameters.AddWithValue("@MaNS", donDat.MaNS);
                cmd.Parameters.AddWithValue("@TongGiaTri", donDat.TongGiaTri);

                int maSoDonMoi = (int)cmd.ExecuteScalar();

                foreach (var ct in chiTietList)
                {
                    string queryCT = @"INSERT INTO ChiTietDonDat (MaSoDonDat, MaSoTour, SoLuongVe, GiaMua) 
                                   VALUES (@MaSoDonDat, @MaSoTour, @SoLuongVe, @GiaMua)";
                    SqlCommand cmdCT = new SqlCommand(queryCT, conn, transaction);
                    cmdCT.Parameters.AddWithValue("@MaSoDonDat", maSoDonMoi);
                    cmdCT.Parameters.AddWithValue("@MaSoTour", ct.MaSoTour);
                    cmdCT.Parameters.AddWithValue("@SoLuongVe", ct.SoLuongVe);
                    cmdCT.Parameters.AddWithValue("@GiaMua", ct.GiaMua);
                    cmdCT.ExecuteNonQuery();
                }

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

    public DonDatTourDTO LayDonDatTourTheoMa(int ma)
    {
        return donDatTourDAL.LayDonDatTourTheoMa(ma);
    }

    public List<ChiTietDonDatDTO> LayChiTietDonDatTour(int maSoDonDat)
    {
        return donDatTourDAL.LayChiTietTheoMaDon(maSoDonDat);
    }

    public void UpdateDonDatTour(DonDatTourDTO don)
    {
        donDatTourDAL.UpdateDonDatTour(don);
    }

    public bool DeleteDonDatTour(int maDonDat)
    {
        return donDatTourDAL.DeleteDonDatTour(maDonDat);
    }

    public ChiTietDonDatDTO GetChiTietDonDat(int maChiTietDonDat)
    {
        return donDatTourDAL.GetChiTietDonDatByMaCT(maChiTietDonDat);
    }
}
