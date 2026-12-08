using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Domain.Interface.Repositories;
using Equipment_Renatal_System.Domain.Interface.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Service
{
    public class AuthUserService:IAuthService
    {
        private  IUserRepositori _userRepositori;

        public bool Login(string username, string password)
        {
            throw new NotImplementedException();
        }

        public void Register(int id, User user)
        {
            throw new NotImplementedException();
        }
    }
}
