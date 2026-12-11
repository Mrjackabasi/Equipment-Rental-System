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
    public class AuthService : IAuthService
    {

        private readonly IUserRepository _userRepository;
        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public Result<User> Login(string username, string password)
        {
            User? user = _userRepository.GetByUserName(username);

            if (user == null)
            {
                return Result<User>.Failure("User not found");
            }

            var passwordResult = _userRepository.CheckPassword(username, password);

            if (!passwordResult.IsSuccess)
            {
                return Result<User>.Failure(passwordResult.Message);
            }

            return Result<User>.Success("Login successful", user);
        }

        public Result<bool> Register(User currentUser)
        {
            User? exisitingUser = _userRepository.GetByUserName(currentUser.UserName);
            if (exisitingUser != null)
            {
                return Result<bool>.Failure("Username already exists.");
            }
            User? existingPhonNumber = _userRepository.GetByPhoneNumber(currentUser.PhoneNumber);
            if (existingPhonNumber != null) { return Result<bool>.Failure("phone number already exists."); }

            currentUser.Role = UserRole.Customer;
            _userRepository.Add(currentUser);
            return Result<bool>.Success("Registring successful", true);
        }
    }
}