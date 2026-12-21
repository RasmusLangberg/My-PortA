using System;
using System.Collections.Generic;
using System.Text;

namespace My_PortA.Repository
{
    public interface ISaleRepository //Interface der definerer de metoder til håndtering af salg i databasen
    {

        Task AddSaleToDatabase(DateTime dateOfSale, Decimal totalPice); //Gemmer salg i database med salgsdato og samlet pris

        


    }
}
