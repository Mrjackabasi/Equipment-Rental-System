using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Interfaces
{
  public  interface  IStorage<T>
    {
        void Save(List<T> Entity);
        List<T> GetAll();

    }
}
