using Equipment_Renatal_System.Interface.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.DataAcces
{
    internal class InMemoryStorage<T> : IStorage<T>
    {
        public List<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            throw new NotImplementedException();
        }
    }
}
