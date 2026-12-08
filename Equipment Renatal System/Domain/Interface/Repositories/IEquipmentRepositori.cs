using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Interface.Repositories
{
      interface IEquipmentRepositori
    {
        List<Equipment> GetAllEquipment();
       List< Equipment> CreateRental();
       void DeleteEquipment(Equipment equipment);
        void UpdateEquipment(Equipment equipment);


        


    }
}
