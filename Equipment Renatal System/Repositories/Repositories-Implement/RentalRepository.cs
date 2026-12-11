using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Domain.Enums;
using Equipment_Renatal_System.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Repositories.Repositories_Implement
{
    public class RentalRepository:GenericRepository<Rental>,IRentalRepository
    {
        private readonly IStorage<Rental> _storage;
        public RentalRepository(IStorage<Rental> storage):base (storage) => _storage = storage;


        public List<Rental> GetActiveRental()
        {
            return _storage.GetAll()
                .Where(r=> r.RentalStatus==RentalStatus.Active).ToList();
        }

        public List<Rental> GetByUserId(Guid userId)
        {
            return _storage.GetAll().Where(r=> r.UserId==userId).ToList();
        }
    }
}
