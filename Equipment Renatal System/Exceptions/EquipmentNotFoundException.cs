using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Exceptions
{
    public class EquipmentNotFoundException:Exception
    {
        public EquipmentNotFoundException(Guid id):base($"Equipmnet With Id{id} was not found.")
        {
            
        }
        
    }
}
