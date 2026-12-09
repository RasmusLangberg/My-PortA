using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Repository
{
    public interface ISaleRepository
    {

        Task AddSaleToDatabase(DateTime dateOfSale, Decimal totalPice);

        


    }
}
