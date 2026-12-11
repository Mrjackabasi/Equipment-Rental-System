using Equipment_Renatal_System.Domain._common;
using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Services.Interfaces
{
   public  interface IAuthService
    {
      Result<User> Login(string username, string password);
        Result<bool> Register(User currentUser);
    }
}
