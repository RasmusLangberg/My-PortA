using Azure.Identity;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using My_PortA.Database;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Windows;

namespace My_PortA.Database
{
    public class DatabaseConnection
    {

        public static SqlConnection Connection {  get; set; }

        public static async Task OpenConnectionAsync()
        {
            string connectionString = "Server=tcp:gruppe6.database.windows.net,1433;" + "Initial Catalog=MyportA;" + "Encrypt=True;" + "TrustServerCertificate=False;" + "Connection Timeout=30;" + "Authentication=\"Active Directory Default\";";
            
            Connection = new SqlConnection(connectionString); // vi bruger ingen using foran fordi using lukker forbindelsen efter hele metoden er kørt, using bliver brugt ved hver metode inde i productRepos.  conncention er en propperty så den kan tilgås af andre klasser i programmet.

            await Connection.OpenAsync();

        }
        

     










    }                          
}
