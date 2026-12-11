
using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Domain.Enums;
using Equipment_Renatal_System.Repositories.Interfaces;

namespace Equipment_Renatal_System.DataAcces
{
    public class SeedData
    {
        private readonly IUserRepository _userRepository;
        private readonly IEquipmentRepository _equipmentRepository;

        public SeedData(
            IUserRepository userRepository,
            IEquipmentRepository equipmentRepository)
        {
            _userRepository = userRepository;
            _equipmentRepository = equipmentRepository;
        }

        public void InitializeSeed()
        {
            SeedUsers();
            SeedEquipments();
        }

        private void SeedUsers()
        {
            if (_userRepository.GetValues().Count > 0)
                return;

            User user1 = new User
            {
                FisrtName = "Ali",
                LastName = "Ahmadi",
                UserName = "ali",
                PhoneNumber = "09121111111",
                Email = "ali@example.com",
                Password = "Ali@123",
                Role = UserRole.Customer
            };

            User user2 = new User
            {
                FisrtName = "Reza",
                LastName = "Mohammadi",
                UserName = "reza",
                PhoneNumber = "09122222222",
                Email = "reza@example.com",
                Password = "Reza@123",
                Role = UserRole.Customer
            };

            _userRepository.Add(user1);
            _userRepository.Add(user2);
        }

        private void SeedEquipments()
        {
            if (_equipmentRepository.GetValues().Count > 0)
                return;

            EquimpentType defaultType =
                Enum.GetValues<EquimpentType>()[0];

            Equipment equipment1 = new Equipment
            {
                Name = "Drilling Machine",
                DailyRentalPrice = 250000,
                EquipmentType = defaultType,
                EquipmentStatus = EquipmentStatus.Available
            };

            Equipment equipment2 = new Equipment
            {
                Name = "Electric Saw",
                DailyRentalPrice = 350000,
                EquipmentType = defaultType,
                EquipmentStatus = EquipmentStatus.Available
            };

            Equipment equipment3 = new Equipment
            {
                Name = "Industrial Generator",
                DailyRentalPrice = 500000,
                EquipmentType = defaultType,
                EquipmentStatus = EquipmentStatus.Available
            };

            _equipmentRepository.Add(equipment1);
            _equipmentRepository.Add(equipment2);
            _equipmentRepository.Add(equipment3);
        }
    }
}
