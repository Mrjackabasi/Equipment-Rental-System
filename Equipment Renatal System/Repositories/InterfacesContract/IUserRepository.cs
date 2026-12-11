using Equipment_Renatal_System.Domain._common;
using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Interfaces
{
    public interface IUserRepository:IRepository<User>
    {
        User GetbyId(Guid id);
        User GetByUserName(string userName);
        User GetByPhoneNumber(string phoneNumber);
        Result<bool> CheckPassword(string userName, string password);
    }
}
