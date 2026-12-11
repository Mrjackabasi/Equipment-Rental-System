using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Repositories_Implement
{
    public class GenericRepository<T> : IRepository<T> where T : BaseEntities
    {
        private readonly IStorage<T> _storage;
        public GenericRepository(IStorage<T> storage)
        {
            _storage = storage;
        }

        public void Add(T entity)
        {
           List<T> list = _storage.GetAll();
            list.Add(entity);
            _storage.Save(list);
        }

        public void Delete(T entity)
        {
            List<T> entities = _storage.GetAll();
            entities.RemoveAll(e =>  e.Id == entity.Id);
            _storage.Save(entities);
        }

        public List<T> GetValues()
        {
            return _storage.GetAll();
        }

        public void Update(T entity)
        {
            List<T> entities = _storage.GetAll();

            int index = entities.FindIndex(e => e.Id == entity.Id);

            if (index == -1)
                return;

            entities[index] = entity;

            _storage.Save(entities);
        }
        public T? GetById(Guid id)
        {
          return _storage.GetAll().FirstOrDefault(e => e.Id == id);
        }
    }
}
