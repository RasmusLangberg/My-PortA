using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace My_PortA.Database
{
    public class DatabaseConnection
    {
        public static SqlConnection Connection { get; set; } = null!;

        public static async Task OpenConnectionAsync()
        {
            string connectionString =
                "Server=tcp:gruppe6.database.windows.net,1433;" +
                "Initial Catalog=MyportA;" +
                "Encrypt=True;" +
                "TrustServerCertificate=False;" +
                "Connection Timeout=30;" +
                "Authentication=\"Active Directory Default\";";

            Connection = new SqlConnection(connectionString);

            await Connection.OpenAsync();
        }
    }
}