using Equipment_Renatal_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Entities
{
    public class Rental:BaseEntities
    {
        public Guid UserId { get; set; }
        public Guid EquipmentId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly ExpectedRentalDate { get; set; }
        public DateTime ?   ActualRentalDate { get; set; }
        public int RentalDays { get; set; }
        public decimal DailyRentalPrice { get; set; }
        public decimal TotalPrice  { get; set; }
        public RentalStatus RentalStatus { get; set; }



    }
}
