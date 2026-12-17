using Microsoft.Data.SqlClient;
using My_PortA.Database;
using My_PortA.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;
using System.Windows;

namespace My_PortA.Repository
{
    public class ProductRepository : IProductRepository
    {
        public async Task CreateProduct(string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, string COO, int id, string Colour)
        {
            DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand("UspCreateProduct",DatabaseConnection.Connection); //Query i databasen

            command.CommandType = System.Data.CommandType.StoredProcedure; // her defineres at det er en stored procedure den kan finde med det navn

            command.Parameters.AddWithValue("SKU", SKU);
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("Name", Name);
            command.Parameters.AddWithValue("Colour", Colour);
            command.Parameters.AddWithValue("Price", Price);
            command.Parameters.AddWithValue("Catagory", Catagory); // vi bruger parameter i steder for at skrive det direkte i "new sqlcommand()" for at ungå sql injecktion 
            command.Parameters.AddWithValue("Size", Size);
            command.Parameters.AddWithValue("Description", Description);
            command.Parameters.AddWithValue("Material", Material);
            command.Parameters.AddWithValue("COO", COO);

            await command.ExecuteNonQueryAsync(); // her fortæller vi sql execute uden af retunere noget (void)

        }

        public async Task DeleteProduct(int id)
        {
           await DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand("UspDeleteProduct", DatabaseConnection.Connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("Id", id);

            await command.ExecuteNonQueryAsync();

        }

        public async Task<List<Product>> ReadAll()
        {
            await DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand("UspReadAllProducts", DatabaseConnection.Connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            using SqlDataReader reader = await command.ExecuteReaderAsync(); // retunere data

            List<Product> products = new List<Product>(); // opretter en liste

            while (await reader.ReadAsync()) // samler dataen op og opretter objekt
            {
                int id = reader.GetInt32(reader.GetOrdinal("id"));
                string SKU = reader.GetString(reader.GetOrdinal("SKU"));
                string Name = reader.GetString(reader.GetOrdinal("Name"));
                decimal Price = reader.GetDecimal(reader.GetOrdinal("Price"));
                string Catagory = reader.GetString(reader.GetOrdinal("Category"));
                string Size = reader.GetString(reader.GetOrdinal("Size"));
                string Description = reader.GetString(reader.GetOrdinal("Description"));
                string Material = reader.GetString(reader.GetOrdinal("Material"));
                string COO = reader.GetString(reader.GetOrdinal("COO"));
                string Colour = reader.GetString(reader.GetOrdinal("Colour"));

                var product = new Product(SKU, Name,Catagory,COO,Price,Description,Colour,Material,Size,id);

                products.Add(product);
            }
               return products;
        }

        public async Task UpdateProduct(int Id,string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, string COO, string colour)
        {
            await DatabaseConnection.OpenConnectionAsync();

            using var command = new SqlCommand($"UspUpdateProduct", DatabaseConnection.Connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;


            command.Parameters.AddWithValue("Id", Id);
            command.Parameters.AddWithValue("SKU", SKU);
            command.Parameters.AddWithValue("Name", Name);
            command.Parameters.AddWithValue("Price", Price);
            command.Parameters.AddWithValue("Catagory", Catagory); 
            command.Parameters.AddWithValue("Size", Size);
            command.Parameters.AddWithValue("Description", Description);
            command.Parameters.AddWithValue("Material", Material);
            command.Parameters.AddWithValue("COO", COO);
            command.Parameters.AddWithValue("Colour", colour);


            await command.ExecuteNonQueryAsync();


        }
    }
}
