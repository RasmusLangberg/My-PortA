using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace My_PortA.Database
{
    public class DatabaseConnection
    {
        public static SqlConnection Connection { get; set; } = null!;

        public static async Task OpenConnectionAsync()
        {
            string connectionString ="";

            Connection = new SqlConnection(connectionString);

            await Connection.OpenAsync();
        }
    }
}