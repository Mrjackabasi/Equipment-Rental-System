using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Interface.Services
{
     interface IStorage<T>
    {
        void Save();
         public List<T> GetAll();


    }
}
