using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Interface.Services
{
     interface IStorage<T>
    {
        void Save();
         public List<T> GetAll();


    }
}
