using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Repositories_Implement
{
    public class EquipmentRepository : GenericRepository<Equipment>, IEquipmentRepository
    {
        private readonly IStorage<Equipment> _storage;
        public EquipmentRepository(IStorage<Equipment> storage) : base(storage) => _storage = storage;



        public List<Equipment> GetAvailable()
        {
            return _storage.GetAll()
                .Where(e => e.EquipmentStatus == Domain.Enums.EquipmentStatus.Available).ToList();
        }



    }
}

