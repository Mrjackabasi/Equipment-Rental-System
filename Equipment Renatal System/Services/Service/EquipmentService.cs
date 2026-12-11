using Equipment_Renatal_System.Domain._common;
using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Domain.Enums;
using Equipment_Renatal_System.Repositories.Interfaces;
using Equipment_Renatal_System.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Services.Service
{
    public class EquipmentService : IEquipmentService
    {
        private readonly IEquipmentRepository _equipmentRepository;
        public EquipmentService(IEquipmentRepository equipmentRepository)
        {

            _equipmentRepository = equipmentRepository;
        }

        public Result<bool> AddEquipmnet(Equipment equipment)
        {
            if (string.IsNullOrWhiteSpace(equipment.Name))
            {
                return Result<bool>.Failure("Equipmnet name is required");

            }
            if (equipment.DailyRentalPrice <= 0)
            {
                return Result<bool>.Failure("Invalid rental price");
            }
            equipment.EquipmentStatus = EquipmentStatus.Available;
            _equipmentRepository.Add(equipment);
            return Result<bool>.Success("Equipmnet addes successFully", true);
        }

        public Result<List<Equipment>> GetAvailableEquipmnet(Equipment equipment)
        {


            List<Equipment> equipmnets = _equipmentRepository.GetAvailable();

            if (equipmnets.Count == 0)
            {
                return Result<List<Equipment>>.Failure(" Not Found Available Equipmnet");
            }


            return Result<List<Equipment>>.Success("Available Equipmnet retrieved SuccessFully", equipmnets);
        }

        public Result<bool> UpdateEquipmnet(Equipment equipment)
        {
            Equipment exisitEquipmnet = _equipmentRepository.GetById(equipment.Id);
            if (exisitEquipmnet == null)
            {
                return Result<bool>.Failure("Equipmnet not found");
            }
            if (string.IsNullOrWhiteSpace(equipment.Name))
            {

                return Result<bool>.Failure("equipmnet name is required.");
            }
            if (equipment.DailyRentalPrice <= 0)
            {
                return Result<bool>.Failure("Invalid rental price.");
            }
            _equipmentRepository.Update(equipment);
            return Result<bool>.Success("Update Equipmnet Was SuccessFully.", true);

        }
        public Result<Equipment> GetEquipmentById(Guid id, User currentUser)
        {
            if (currentUser.Role != UserRole.Admin)
            {
                return Result<Equipment>.Failure(
                    "Access denied. Admin only");
            }

            Equipment? equipment = _equipmentRepository.GetById(id);

            if (equipment == null)
            {
                return Result<Equipment>.Failure(
                    "Equipment not found");
            }

            return Result<Equipment>.Success(
                "Equipment found successfully",
                equipment);
        }
        public Result<List<Equipment>> GetAllEquipments(User currentUser)
        {
            if (currentUser.Role != UserRole.Admin)
                return Result<List<Equipment>>.Failure("Access denied. Admin only");

            List<Equipment> equipments = _equipmentRepository.GetValues();

            return Result<List<Equipment>>.Success(
                "Equipments retrieved successfully",
                equipments);
        }


    }

}
