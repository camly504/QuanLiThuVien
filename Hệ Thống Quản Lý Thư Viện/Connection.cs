using System.Data.SqlClient;

namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    internal class Connection
    {
        private static string stringConnection =
    @"Data Source=CAMLY;
      Initial Catalog=QuanLiTV;
      User ID=sa;
      Password=camly2004@;
      Encrypt=False;
      TrustServerCertificate=True;";

        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(stringConnection);
        }
    }
}