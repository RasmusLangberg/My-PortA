using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class ItemStock
    {
        public List<Product> ProductStock { get; set; }


        public ItemStock(List<Product> productStock) 
        { 
        
            ProductStock = productStock;
        
        }


    }
}
