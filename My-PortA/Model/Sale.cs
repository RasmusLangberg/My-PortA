using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Sale
    {
        public int Id { get; set; }

        public List<Product> LineItems { get; set; }

        public DateTime DateOfSale { get; set; }

    


        public Sale(List<Product> lineItems,decimal totalPrice)
        {
            LineItems = lineItems;
            DateOfSale = DateTime.Now;
            
            
        }


        



    }
}
