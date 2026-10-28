using Microsoft.Data.SqlClient;
namespace rotalyz.Data
{
    public static class DbConnection
    {
        public static readonly string connectionString =
            @"Data Source=localhost;
            Initial Catalog=RotalyzDB;
            Integrated Security=True;
            Persist Security Info=False;
            Pooling=False;MultipleActiveResultSets=False;
            Encrypt=True;TrustServerCertificate=True;
            Application Name=""SQL Server Management Studio"";
            Command Timeout=0";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
