using Microsoft.Data.SqlClient;
using My_PortA.Database;
using My_PortA.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

namespace My_PortA.Repository
{
    public class ProductRepository : IProductRepository
    {
        //Productrepo håndterer comms mellem systemet og databasen for produkter
        //Klassen implementerer IProductRepo og indeholder metoderne til CRUD operationerne
        private SqlConnection CreateConnection()            //opretter og returnerer forbindelse til vores sql server database
        {
            return new SqlConnection(
                "Server=tcp:gruppe6.database.windows.net,1433;" +
                "Initial Catalog=MyportA;" +
                "Encrypt=True;" +
                "TrustServerCertificate=False;" +
                "Connection Timeout=30;" +
                "Authentication=\"Active Directory Default\";");
        }
        //opretter nyt produkt i databasen
        public async Task CreateProduct(string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, string COO, int id, string Colour)
        {
            
            //opretter databaseforbindelse og åbner den asynkront

            using var connection = CreateConnection();
            await connection.OpenAsync();

            using var command = new SqlCommand("UspCreateProduct", connection);

            command.CommandType = System.Data.CommandType.StoredProcedure; // her defineres at det er en stored procedure den kan finde med det navn


            //tilføjer produkt oplysninger som parametre til vores stored procedured

            command.Parameters.AddWithValue("SKU", SKU);
            command.Parameters.AddWithValue("@NewId", id);
            command.Parameters.AddWithValue("Name", Name);
            command.Parameters.AddWithValue("@Colour", (object)Colour ?? DBNull.Value);
            command.Parameters.AddWithValue("Price", Price);
            command.Parameters.AddWithValue("Catagory", Catagory); // vi bruger parameter i steder for at skrive det direkte i "new sqlcommand()" for at ungå sql injecktion 
            command.Parameters.AddWithValue("@Size", (object)Size ?? DBNull.Value);
            command.Parameters.AddWithValue("Description", Description);
            command.Parameters.AddWithValue("@Material", (object)Material ?? DBNull.Value);
            command.Parameters.AddWithValue("COO", COO);

            await command.ExecuteNonQueryAsync(); // her fortæller vi sql execute uden af retunere noget (void)

        }

        //sletter et produkt fra databasen ud fra produkt id
        public async Task DeleteProduct(int id)
        {
            using var connection = CreateConnection();
            await connection.OpenAsync();

            using var command = new SqlCommand("UspDeleteProduct", connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("Id", id);

            await command.ExecuteNonQueryAsync();
        }



        public async Task<List<Product>> ReadAll()
        {
            using var connection = CreateConnection();
            await connection.OpenAsync();

            using var command = new SqlCommand("UspReadAllProducts", connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            List<Product> products = new List<Product>();

            while (await reader.ReadAsync()) // samler dataen op og opretter objekt
            {
                int id = reader.GetInt32(reader.GetOrdinal("id"));
                string SKU = reader.GetString(reader.GetOrdinal("SKU"));
                string Name = reader.GetString(reader.GetOrdinal("Name"));
                decimal Price = reader.GetDecimal(reader.GetOrdinal("Price"));
                string Catagory = reader.GetString(reader.GetOrdinal("Category"));
                string Size = reader["Size"]?.ToString() ?? "";
                string Description = reader["Description"]?.ToString() ?? "";
                string Material = reader["Material"]?.ToString() ?? "";
                string COO = reader["COO"]?.ToString() ?? "";
                string Colour = reader["Colour"]?.ToString() ?? "";
                var product = new Product(SKU, Name, Catagory, COO, Price, Description, Colour, Material, Size, id);

                products.Add(product);

            }
               return products;
        }

        public async Task UpdateProduct(int Id,string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, string COO, string colour)
        {
            using var connection = CreateConnection();
            await connection.OpenAsync();

            using var command = new SqlCommand($"UspUpdateProduct", connection);

            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("Id", Id);
            command.Parameters.AddWithValue("SKU", SKU);
            command.Parameters.AddWithValue("Name", Name);
            command.Parameters.AddWithValue("Price", Price);
            command.Parameters.AddWithValue("Catagory", Catagory);
            command.Parameters.AddWithValue("Size", (object)Size ?? DBNull.Value);
            command.Parameters.AddWithValue("Description", Description);
            command.Parameters.AddWithValue("Material", (object)Material ?? DBNull.Value);
            command.Parameters.AddWithValue("COO", COO);
            command.Parameters.AddWithValue("Colour", (object)colour ?? DBNull.Value);

            await command.ExecuteNonQueryAsync();


        }
    }
}
