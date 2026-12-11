using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Interfaces
{
     public interface IRentalRepository:IRepository<Rental>
    {
        Rental GetById(Guid id);
        List<Rental>GetByUserId(Guid userId);
        List<Rental> GetActiveRental();
    }
}
