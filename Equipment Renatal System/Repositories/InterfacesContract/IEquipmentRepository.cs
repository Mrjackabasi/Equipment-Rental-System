using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Interfaces
{
    public  interface IEquipmentRepository:IRepository<Equipment>
    {
        Equipment GetById(Guid id);

        List<Equipment> GetAvailable();
    }
}
