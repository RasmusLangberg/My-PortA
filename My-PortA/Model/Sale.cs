using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Sale
    {
        public List<Product> Products { get; set; }

        public DateTime DateOfSale { get; set; }

        public decimal TotalPrice { get; set; }


        public Sale(List<Product> products, DateTime dateOfSale, Decimal totalPrice)
        {
            Products = products;
            DateOfSale = dateOfSale;
            TotalPrice = CalculateTotalPriceOfCart();

        }


        public decimal CalculateTotalPriceOfCart()
        {
          return  TotalPrice = Products.Sum(products => products.Price);

        }



    }
}
