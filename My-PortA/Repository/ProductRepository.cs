using Microsoft.Data.SqlClient;
using My_PortA.Database;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;
using System.Windows;

namespace My_PortA.Repository
{
    public class ProductRepository : IProductRepository
    {
        public async Task CreateProduct(string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, int Quantitiy, string COO)
        {
            DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand("UspCreateProduct",DatabaseConnection.Connection); //Query i databasen

            command.CommandType = System.Data.CommandType.StoredProcedure; // her defineres at det er en stored procedure den kan finde med det navn

            command.Parameters.AddWithValue("SKU", SKU);
            command.Parameters.AddWithValue("Name", Name);
            command.Parameters.AddWithValue("Price", Price);
            command.Parameters.AddWithValue("Catagory", Catagory); // vi bruger parameter i steder for at skrive det direkte i "new sqlcommand()" for at ungå sql injecktion 
            command.Parameters.AddWithValue("Size", Size);
            command.Parameters.AddWithValue("Description", Description);
            command.Parameters.AddWithValue("Material", Material);
            command.Parameters.AddWithValue("Quantitiy", Quantitiy);
            command.Parameters.AddWithValue("COO", COO);

            await command.ExecuteNonQueryAsync(); // her fortæller vi sql execute uden af retunere noget (void)

        }

        public async Task DeleteProduct(int id)
        {
            DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand("UspDeleteProduct", DatabaseConnection.Connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("Id", id);

            await command.ExecuteNonQueryAsync();

        }

        public async Task ReadAll()
        {
            DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand("UspReadAllProducts", DatabaseConnection.Connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            await command.ExecuteReaderAsync(); // retunere data

        }

        public async Task UpdateProduct(int Id,string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, int Quantitiy, string COO)
        {
            DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand($"UspUpdateProduct", DatabaseConnection.Connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("SKU", SKU);
            command.Parameters.AddWithValue("Name", Name);
            command.Parameters.AddWithValue("Price", Name);
            command.Parameters.AddWithValue("Catagory", Catagory); 
            command.Parameters.AddWithValue("Size", Size);
            command.Parameters.AddWithValue("Description", Description);
            command.Parameters.AddWithValue("Material", Material);
            command.Parameters.AddWithValue("Quantitiy", Quantitiy);
            command.Parameters.AddWithValue("COO", COO);
            command.Parameters.AddWithValue("Id", Id);


            await command.ExecuteNonQueryAsync();


        }
    }
}
