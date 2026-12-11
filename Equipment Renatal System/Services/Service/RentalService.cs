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
    public class RentalService : IRentalService
    {
        private readonly IRentalRepository _rentalRepository;
        private readonly IEquipmentRepository _equipmentRepository;
        public RentalService(IRentalRepository rentalRepository, IEquipmentRepository equipmentRepository)
        {
            _rentalRepository = rentalRepository;
            _equipmentRepository = equipmentRepository;
        }
        public Result<List<Rental>> GetAllRentals(User currentUser)
        {
            if (currentUser.Role != UserRole.Admin)
                return Result<List<Rental>>.Failure(
                    "Access denied. Admin only");

            List<Rental> rentals = _rentalRepository
                .GetValues()
                .Where(r => r.RentalStatus == RentalStatus.Active)
                .ToList();

            return Result<List<Rental>>.Success(
                "Active rentals retrieved successfully",
                rentals);

        }

        public Result<decimal> GetTotalRevenue(User currentUser)
        {
            if (currentUser.Role != UserRole.Admin)
                return Result<decimal>.Failure(
                    "Access denied. Admin only");

            decimal totalRevenue = _rentalRepository
                .GetValues()
                .Where(r => r.RentalStatus == RentalStatus.Completed)
                .Sum(r => r.TotalPrice);

            return Result<decimal>.Success(
                "Total revenue calculated successfully",
                totalRevenue);
        }

        public Result<List<Rental>> GetUserRentals(Guid userId)
        {
            List<Rental> rentals = _rentalRepository
               .GetValues()
               .Where(r => r.UserId == userId)
               .ToList();

            return Result<List<Rental>>.Success(
                "User rentals retrieved successfully",
                rentals);
        }

        public Result<bool> RentEquipment(Guid userId, Guid equipmentId, int rentalDays)
        {
            if (rentalDays <= 0)
                return Result<bool>.Failure(
                    "Rental days must be greater than zero");

      
            Equipment? equipment =
                _equipmentRepository.GetById(equipmentId);

            if (equipment == null)
                return Result<bool>.Failure("Equipment not found");

     
            if (equipment.EquipmentStatus != EquipmentStatus.Available)
                return Result<bool>.Failure(
                    "Equipment is not available");

            if (equipment.DailyRentalPrice <= 0)
                return Result<bool>.Failure(
                    "Invalid daily rental price");

       
            DateOnly today =
                DateOnly.FromDateTime(DateTime.Today);

            decimal totalPrice =
                equipment.DailyRentalPrice * rentalDays;

       
            Rental rental = new Rental
            {
                UserId = userId,
                EquipmentId = equipmentId,

                StartDate = today,
                ExpectedRentalDate = today.AddDays(rentalDays),

                ActualRentalDate = null,

                RentalDays = rentalDays,
                DailyRentalPrice = equipment.DailyRentalPrice,
                TotalPrice = totalPrice,

                RentalStatus = RentalStatus.Active
            };

         
            equipment.EquipmentStatus = EquipmentStatus.Rented;

            _equipmentRepository.Update(equipment);

            _rentalRepository.Add(rental);

            return Result<bool>.Success(
                "Equipment rented successfully",
                true);
        }

        

        public Result<bool> ReturnEquipment(Guid rentalId,User currentUser)
        {
            // بررسی دسترسی مدیر
            if (currentUser.Role != UserRole.Admin)
                return Result<bool>.Failure(
                    "Access denied. Admin only");

            // پیدا کردن اجاره
            Rental? rental = _rentalRepository
                .GetValues()
                .FirstOrDefault(r => r.Id == rentalId);

            if (rental == null)
                return Result<bool>.Failure("Rental not found");

            // بررسی تکمیل نشدن اجاره
            if (rental.RentalStatus == RentalStatus.Completed)
                return Result<bool>.Failure(
                    "This rental has already been completed");

            // پیدا کردن تجهیز
            Equipment? equipment =
                _equipmentRepository.GetById(rental.EquipmentId);

            if (equipment == null)
                return Result<bool>.Failure(
                    "Equipment not found");

            // ثبت تاریخ واقعی بازگشت
            rental.ActualRentalDate = DateTime.Now;

            // تغییر وضعیت اجاره
            rental.RentalStatus = RentalStatus.Completed;

            // آزاد کردن تجهیز
            equipment.EquipmentStatus = EquipmentStatus.Available;

            // ذخیره تغییرات
            _rentalRepository.Update(rental);
            _equipmentRepository.Update(equipment);

            return Result<bool>.Success(
                "Equipment returned successfully",
                true);
        }
    }
}
