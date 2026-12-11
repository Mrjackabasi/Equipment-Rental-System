using Equipment_Renatal_System.Domain._common;
using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Services.Interfaces
{
    public interface IRentalService
    {
        Result<bool> RentEquipment(Guid userId, Guid equipmentId, int rentalDays);

        Result<bool> ReturnEquipment(Guid rentalId,User currentUser);

        Result<List<Rental>> GetUserRentals(Guid userId);

        Result<List<Rental>> GetAllRentals(User currentUser);

        public Result<decimal> GetTotalRevenue(User currentUser);
    }
}

