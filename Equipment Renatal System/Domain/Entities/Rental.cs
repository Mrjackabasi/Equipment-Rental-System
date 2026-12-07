using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Entities
{
    public class Rental
    {
        public DateTime TimeOfRent { get; set; }
        public decimal RentalPayment  { get; set; }
        public User User { get; set; }
        public List<Equipment> EquipmentRentals { get; set; }



    }
}
