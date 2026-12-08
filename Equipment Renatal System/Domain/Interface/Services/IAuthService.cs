using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Interface.Services
{
     interface IAuthService
    {
        bool Login(string username, string password);
        void Register(int id ,User user);
    }
}
