using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Product
    {
        public int ProductID {  get; set; }
        public string SKU { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string COO { get; set; } 
        public string Description { get; set; }


        //optional information with nullable properties

        public string? Colour { get; set; }
        public string? Material { get; set; }
        public string? Size { get; set; }


        public Product()
        {
        }


        public Product( string sku, string name, decimal price, string category, int quantity, string coo, string description)  
        {
            SKU = sku;
            Name = name;
            Price = price;
            Category = category;
            Quantity = quantity;
            COO = coo;
            Description = description;
        }
        



    }
}
