using Equipment_Renatal_System.Domain._common;
using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Repositories_Implement
{
    public class UserRepository:GenericRepository<User>,IUserRepository
    {
        private readonly IStorage<User> _storage;
        public UserRepository(IStorage<User> storage): base(storage) => _storage = storage;

        public Result<bool> CheckPassword(string userName,string password)
        {
            User? user = _storage.GetAll().FirstOrDefault(u => u.UserName == userName);
            if(user == null)
            {
                return Result<bool>.Failure("user Not Found .");
            }
            if(user.Password !=password)
            {
                return Result<bool>.Failure("Invalid Password .");

            }
            return Result<bool>.Success("password is correct", true);
                
        }

        public User?GetbyId(Guid id)
        {
            return _storage.GetAll()
        .FirstOrDefault(u => u.Id == id);
        }

        public User?GetByPhoneNumber(string phoneNumber)
        {
            return _storage.GetAll()
         .FirstOrDefault(u => u.PhoneNumber == phoneNumber);
        }

        public User?GetByUserName(string userName)
        {
            return _storage.GetAll()
            .FirstOrDefault(u => u.UserName == userName);
        }


    }
}
