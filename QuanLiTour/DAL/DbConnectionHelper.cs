using System.Data.SqlClient;

namespace DAL
{
    public static class DbConnectionHelper
    {
        //Thay doi chuoi connect o day!
        //private static readonly string ConnectionString = @"Data Source=LUCIGH\MSSQLSERVER01;Initial Catalog=QuanLiTourDL;Integrated Security=True;Encrypt=False";
        private static readonly string ConnectionString = @"Data Source=TRANKHIETLOI\SQLEXPRESS01;Initial Catalog=QuanLiTourDL;Integrated Security=True;Encrypt=False";
        //private static readonly string ConnectionString = @"Data Source=DONGDUY215\SQL2019;Initial Catalog=QuanLiTourDL;Persist Security Info=True;User ID=sa;Password=dongduy215";
        public static SqlConnection Connect()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
