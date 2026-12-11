using Equipment_Renatal_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Dtos.Equipment
{
    public class CreateEquipmentDto
    {
        public string Name { get; set; }
        public decimal DailyRentalPrice { get; set; }
        public EquimpentType  EquimpentTyp { get; set; }
    }
}
