using Equipment_Renatal_System.Domain.Interface.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.DataAcces
{
    internal class FileStorage<T> : IStorage<T>
    {
        private readonly IStorage<T> _Path;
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
