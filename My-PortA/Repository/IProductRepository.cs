using My_PortA.Model;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace My_PortA.Repository
{
    
    public interface IProductRepository //Interface der skal definere de metoder til håndtering af produkter i databasen
    {
        //Opretter nyt produkt i database med de angivne produktoplysninger
        Task CreateProduct(string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, string COO, int id, string Colour);

        //Opdaterer oplysninger på et eksisterende produkt
        Task UpdateProduct(int Id,string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material,string COO, string Colour);

        //Henter alle produkter fra database og returnerer som en liste
        Task<List<Product>> ReadAll();

        //Sletter produkt fra database ud fra ID
        Task DeleteProduct(int id);





    }
}
