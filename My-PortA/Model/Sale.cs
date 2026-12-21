using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Sale
    {
        //unikt id
        public int Id { get; set; }

        //Produkter der indgår i salget
        public List<Product> ShopppingCart { get; set; }


        public DateTime DateOfSale { get; set; }    

    

        //Constructer der opretter salg med en indkøbskurv
        public Sale(List<Product> shopppingCart, decimal totalPrice)
        { //Gemmer produkterne fra indkøbskurv -> salg
             ShopppingCart = shopppingCart;
            DateOfSale = DateTime.Now;
            
            
        }


        



    }
}
