using System;
using System.Collections.Generic;

public class DonDatTourDTO
{
    public int MaSoDonDat { get; set; }
    public int MaSoKH { get; set; }
    public DateTime NgayDat { get; set; }
    public string TrangThai { get; set; }
    public int? MaNS { get; set; }
    public decimal TongGiaTri { get; set; }
    public List<ChiTietDonDatDTO> ChiTietTours { get; set; } = new List<ChiTietDonDatDTO>();

    public DonDatTourDTO() { }
}
