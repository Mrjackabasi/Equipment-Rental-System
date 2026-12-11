using Equipment_Renatal_System.Domain._common;
using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Services.Interfaces
{
      public interface IUserService
    {
        Result<List<User>> GetAllUsers(User currentUser);

        Result<User> GetUserByPhoneNumber(
            string phoneNumber,
            User currentUser);
    }
}
