using Equipment_Renatal_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Entities
{
    public class Equipment:BaseEntities
    {
        public string Name  { get; set; }
        public decimal DailyRentalPrice    { get; set; }
         public EquimpentType EquipmentType { get; set; }
        public decimal EquipmentRentAmount { get; set; }
        public EquipmentStatus EquipmentStatus { get; set; }



    }
}
