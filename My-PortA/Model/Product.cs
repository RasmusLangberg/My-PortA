using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public abstract class Product
    {
        public int ID {  get; set; }
        public string SKU { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }


        
        protected Product( string sku, string name, decimal price, int quantity) 
        {
            SKU = sku;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
        
    }
}
