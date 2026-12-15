using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Product
    {
        public int ProductID { get; set;}
        private static int nextProductID = 1;
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string COO { get; set; } 
        public string Description { get; set; }
        public string? Colour { get; set; }
        public string? Material { get; set; }
        public string? Size { get; set; }


        public Product(string sku, string name, string category,string coo,decimal price ,string description, string colour, string material, string size)  // construcoter uden id paramter (laver selv)
        {
            SKU = sku;
            Name = name;
            Category = category; 
            COO = coo;
            Description = description;
            Price = price;
            Material = material;
            Size = size;
            Colour = colour;
            ProductID = nextProductID++;

        }
        
        public Product(string sku, string name, string category, string coo, decimal price, string description, string colour, string material, string size, int id) // construcoter med id parameter til når vi opretter opjekterne i hukomelsen fra databasen
        {
            SKU = sku;
            Name = name;
            Category = category;
            COO = coo;
            Description = description;
            Price = price;
            Material = material;
            Size = size;
            Colour = colour;
            ProductID = id;
        }


        public override string ToString()
        {
            return $" NAME: {Name}\n CATEGORY: {Category}\n PRICE: {Price}\n SIZE: {Size}\n MATERIAL: {Material}\n COLOUR: {Colour}\n COUNTRY OF ORIGIN: {COO}\n PRODUCT ID {ProductID}\n SKU: {SKU}\n DESCIRPTION: {Description}";
        }
    
    
    }
}
