using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Product
    {
        public int ProductID = 1;
        public string SKU { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string COO { get; set; } 
        public string Description { get; set; }
        public string? Colour { get; set; }
        public string? Material { get; set; }
        public string? Size { get; set; }


        public Product(string sku, string name, string category,string coo,decimal price ,string description, string colour, string material, string size)  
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
            ProductID = ProductID++;
            
        }
        
     

    }
}
