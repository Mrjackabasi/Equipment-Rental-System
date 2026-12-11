using Equipment_Renatal_System.Domain._common;
using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Services.Interfaces
{
    public interface IEquipmentService
    {
        Result<List<Equipment>>GetAvailableEquipmnet(Equipment equipment);

        Result<bool> AddEquipmnet(Equipment equipment);
        Result<bool> UpdateEquipmnet(Equipment equipment);
        public Result<Equipment> GetEquipmentById(Guid id, User currentUser);

        Result<List<Equipment>> GetAllEquipments(User currentUser);

    }
}
