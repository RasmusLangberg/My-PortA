using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace My_PortA.Repository
{
    public interface IProductRepository
    {
        Task CreateProduct(string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material, string COO, int id);

        Task UpdateProduct(int Id,string SKU, string Name, decimal Price, string Catagory, string Size, string Description, string Material,string COO, int id);

        Task ReadAll();

        Task DeleteProduct(int id);





    }
}
