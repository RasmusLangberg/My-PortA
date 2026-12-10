using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Sale
    {
        public int Id { get; set; }

        public List<Product> ShopppingCart { get; set; }

        public DateTime DateOfSale { get; set; }    

    


        public Sale(List<Product> shopppingCart, decimal totalPrice)
        {
            ShopppingCart = shopppingCart;
            DateOfSale = DateTime.Now;
            
            
        }


        



    }
}
