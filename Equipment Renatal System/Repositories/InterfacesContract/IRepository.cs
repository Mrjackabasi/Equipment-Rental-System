using Equipment_Renatal_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Interfaces
{
      public interface IRepository<T> where T : BaseEntities
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        List<T> GetValues();
    }
}
