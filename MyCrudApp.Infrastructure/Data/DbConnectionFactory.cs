using Microsoft.Data.SqlClient;

namespace MyCrudApp.Infrastructure.Data
{
    public class DbConnectionFactory
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                "Server=NAZARBEK\\MSSQLSERVER01;Database=NorthWindDb;Integrated Security=True;TrustServerCertificate=True;";

            return new SqlConnection(connectionString);
        }
    }
}
