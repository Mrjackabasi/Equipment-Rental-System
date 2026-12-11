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
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Result<List<User>> GetAllUsers(User currentUser)
        {
            if (currentUser.Role != UserRole.Admin)
            {
                return Result<List<User>>.Failure("Access denied .admin only ");

            }

            List<User> users = _userRepository.GetValues().Where(u => u.Role == UserRole.Customer).ToList();

            return Result<List<User>>.Success("user retrieved successfully");
        }

        public Result<User> GetUserByPhoneNumber(string phoneNumber, User currentUser)
        {
            if (currentUser.Role != UserRole.Admin)
            {
                return Result<User>.Failure(
                    "Access denied. Admin only");
            }

            // بررسی ورودی
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return Result<User>.Failure(
                    "Phone number is required");
            }

            // جست‌وجوی کاربر
            User? user = _userRepository
                .GetByPhoneNumber(phoneNumber);

            if (user == null || user.Role != UserRole.Customer)
            {
                return Result<User>.Failure(
                    "User not found");
            }

            return Result<User>.Success(
                "User found successfully",
                user);
        }
    }

}
