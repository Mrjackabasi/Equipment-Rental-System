using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Interface.Repositories
{
     interface IRentalRepositori
    {

        List<Rental> GetALLRentalHistori();
        Rental GetRental(int id);
        Rental CreateRental(Equipment equipment);


    }
}
