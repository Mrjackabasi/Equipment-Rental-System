using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Entities
{
    public class Equipment:BaseEntities
    {
        public string EquipmentName  { get; set; }
        public string EquipmentNumber    { get; set; }
         public int EquipmentType { get; set; }
        public decimal EquipmentRentFee { get; set; }


    }
}
