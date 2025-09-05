using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DocumentFormat.OpenXml.Bibliography;
using DTO;

namespace BLL
{
    public class BaoCaoThongKeBLL
    {
        private BaoCaoThongKeDAL baoCaoThongKeDAL = new BaoCaoThongKeDAL();

        public List<(string,double)> getRevenueByMonths(int year)
        {
            return baoCaoThongKeDAL.getRevenueByMonths(year);
        }

        public List<(string, double)> getRevenueByTypes()
        {
            return baoCaoThongKeDAL.getRevenueByTypes();
        }

        public List<(int, int, string)> getCompletedOrdersByTour()
        {
            return baoCaoThongKeDAL.getCompletedOrdersByTour();
        }

        public (int TourCount, double Revenue) getTotalRevenue()
        {
            return baoCaoThongKeDAL.getTotalRevenue();
        }
    }
}
