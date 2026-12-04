using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Model
{
    public class ProductOverview
    {

        public List<Product> products = new List<Product>();

        //create new product

        public void CreateProduct(Product product)
        {
            products.Add(product);
        }


        //edit existing product
        public void EditProduct(Product editedProduct)
        {
            foreach (Product existingProduct in products)
            {
                if (existingProduct.ProductID == editedProduct.ProductID)
                {
                    existingProduct.SKU = editedProduct.SKU;
                    existingProduct.Name = editedProduct.Name;
                    existingProduct.Price = editedProduct.Price;
                    existingProduct.Category = editedProduct.Category;
                    existingProduct.Quantity = editedProduct.Quantity;
                    existingProduct.COO = editedProduct.COO;
                    existingProduct.Description = editedProduct.Description;
                    existingProduct.Colour = editedProduct.Colour;
                    existingProduct.Material = editedProduct.Material;
                    existingProduct.Size = editedProduct.Size;

                    break;

                }
            }



        }

        //delete existing product
        public void DeleteProduct(int productID)
        {
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].ProductID == productID)
                {
                    products.RemoveAt(i);
                    break;
                }
            }
        }

    }
}
