using Microsoft.Data.SqlClient;
using My_PortA.Database;
using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Repository
{
    internal class SaleRepository : ISaleRepository
    {
        public async Task AddSaleToDatabase(DateTime dateOfSale, Decimal totalPrice)
        {
            await DatabaseConnection.OpenConnectionAsync();

            using var Command = new SqlCommand("UspAddSaleToDatabase",DatabaseConnection.Connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };


            Command.Parameters.AddWithValue("DateOfSale",dateOfSale);
            Command.Parameters.AddWithValue("TotalPrice",totalPrice);

            await Command.ExecuteNonQueryAsync();


        }
    }
}
    