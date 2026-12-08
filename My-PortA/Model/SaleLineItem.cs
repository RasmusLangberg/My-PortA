using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class SaleLineItem // Repræsenterer én linje på kvitteringen. Den kobler ét produkt sammen med antallet kunden køber og prisen på købstidspunktet.
    {
        public Product Product { get; set; }
        public int Quantity { get; set; } // Antal kunden køber
        public decimal UnitPrice { get; set; } // Prisen på købstidspunktet

        public decimal LineTotal => Quantity * UnitPrice;

        public SaleLineItem(Product product, int quantity = 1)
        {
            Product = product;
            Quantity = quantity;
            UnitPrice = product.Price;
        }

    }
}
