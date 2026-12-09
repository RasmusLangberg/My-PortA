using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class Sale
    {
        public List<Product> ProductsInCart { get; set; }

        public DateTime DateOfSale { get; set; }

        public decimal TotalPrice { get; set; }


        public Sale(List<Product> products, DateTime dateOfSale, Decimal totalPrice)
        {
            ProductsInCart = products;
            DateOfSale = dateOfSale;
            TotalPrice = CalculateTotalPriceOfCart();

        }


        public decimal CalculateTotalPriceOfCart()
        {
          return  TotalPrice = ProductsInCart.Sum(products => products.Price);

        }



    }
}
