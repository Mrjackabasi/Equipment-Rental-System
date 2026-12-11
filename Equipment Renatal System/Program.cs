
using Equipment_Renatal_System.DataAcces;
using Equipment_Renatal_System.Domain.Entities;
using Equipment_Renatal_System.Domain.Enums;
using Equipment_Renatal_System.Repositories.Interfaces;
using Equipment_Renatal_System.Repositories.Repositories_Implement;
using Equipment_Renatal_System.Services.Service;

namespace Equipment_Renatal_System
{
    public class Program
    {
        private static AuthService _authService = null!;
        private static EquipmentService _equipmentService = null!;
        private static RentalService _rentalService = null!;
        private static UserService _userService = null!;

        static void Main(string[] args)
        {
            // 1. Storage
            IStorage<User> userStorage =
                new FileStorage<User>("Data/users.json");

            IStorage<Equipment> equipmentStorage =
                new FileStorage<Equipment>("Data/equipments.json");

            IStorage<Rental> rentalStorage =
                new FileStorage<Rental>("Data/rentals.json");

            // 2. Repository
            IUserRepository userRepository =
                new UserRepository(userStorage);

            IEquipmentRepository equipmentRepository =
                new EquipmentRepository(equipmentStorage);

            IRentalRepository rentalRepository =
                new RentalRepository(rentalStorage);

            _authService = new AuthService(userRepository);

            _equipmentService =
                new EquipmentService(equipmentRepository);

            _rentalService =
                new RentalService(rentalRepository, equipmentRepository);

            _userService = new UserService(userRepository);



            SeedData seedData = new SeedData(userRepository, equipmentRepository);


            seedData.InitializeSeed();

            // 4. Initialize Admin
            InitializeAdmin(userRepository);

            // 5. Start application
            MainMenu();
        }

        static void InitializeAdmin(IUserRepository userRepository)
        {
            User? admin = userRepository.GetByUserName("admin");

            if (admin != null)
                return;

            User newAdmin = new User
            {
                FisrtName = "System",
                LastName = "Admin",
                UserName = "admin",
                PhoneNumber = "09120000000",
                Email = "admin@example.com",
                Password = "Admin@123",
                Role = UserRole.Admin
            };

            userRepository.Add(newAdmin);
        }

        static void MainMenu()
        {
            Console.Clear();

            Console.WriteLine("=========== Equipment Rental ===========");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("3. Exit");

            Console.Write("Select: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LoginMenu();
                    break;

                case "2":
                    Register();
                    MainMenu();
                    break;

                case "3":
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    MainMenu();
                    break;
            }
        }
        static void LoginMenu()
        {
            Console.Clear();

            Console.WriteLine("=========== Login ===========");

            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            var result = _authService.Login(username, password);

            if (!result.IsSuccess)
            {
                Console.WriteLine(result.Message);
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();

                MainMenu();
                return;
            }

            User currentUser = result.Data!;

            Console.WriteLine("Login successful!");
            Console.WriteLine($"Welcome {currentUser.FisrtName}");

            Console.ReadKey();

            if (currentUser.Role == UserRole.Admin)
            {
                AdminMenu(currentUser);
            }
            else
            {
                UserMenu(currentUser);
            }
        }
        static void EquipmentManagementMenu(User currentUser)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("======= Equipment Management =======");
                Console.WriteLine("1. Add Equipment");
                Console.WriteLine("2. View All Equipments");
                Console.WriteLine("3. Update Equipment");
                Console.WriteLine("4. Back");

                Console.Write("Select: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddEquipmentMenu();
                        break;

                    case "2":
                        ViewAllEquipments(currentUser);
                        break;

                    case "3":
                        UpdateEquipmentMenu(currentUser);
                        break;

                    case "4":
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void AddEquipmentMenu()
        {
            Console.Clear();

            Console.WriteLine("======= Add Equipment =======");

            Console.Write("Equipment Name: ");
            string name = Console.ReadLine() ?? "";

            Console.WriteLine("\nEquipment Types:");

            foreach (var type in Enum.GetValues<EquimpentType>())
            {
                Console.WriteLine($"{(int)type} - {type}");
            }

            Console.Write("Select Equipment Type: ");
            string? typeInput = Console.ReadLine();

            if (!Enum.TryParse(typeInput, true, out EquimpentType equipmentType))
            {
                Console.WriteLine("Invalid equipment type!");
                Console.ReadKey();
                return;
            }

            Console.Write("Daily Rental Price: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("Invalid price!");
                Console.ReadKey();
                return;
            }

            Equipment equipment = new Equipment
            {
                Name = name,
                EquipmentType = equipmentType,
                DailyRentalPrice = price
            };

            var result = _equipmentService.AddEquipmnet(equipment);

            Console.WriteLine(result.Message);
            Console.ReadKey();
        }
        static void ViewAllEquipments(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("======= All Equipments =======");

            var result = _equipmentService.GetAllEquipments(currentUser);

            if (!result.IsSuccess)
            {
                Console.WriteLine(result.Message);
                Console.ReadKey();
                return;
            }

            foreach (Equipment equipment in result.Data!)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"ID: {equipment.Id}");
                Console.WriteLine($"Name: {equipment.Name}");
                Console.WriteLine($"Type: {equipment.EquipmentType}");
                Console.WriteLine($"Daily Price: {equipment.DailyRentalPrice}");
                Console.WriteLine($"Status: {equipment.EquipmentStatus}");
            }

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        static void UpdateEquipmentMenu(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("======= Update Equipment =======");

            Console.Write("Enter Equipment ID: ");

            if (!Guid.TryParse(Console.ReadLine(), out Guid equipmentId))
            {
                Console.WriteLine("Invalid ID!");
                Console.ReadKey();
                return;
            }

            var searchResult = _equipmentService.GetEquipmentById(equipmentId, currentUser);

            if (!searchResult.IsSuccess)
            {
                Console.WriteLine(searchResult.Message);
                Console.ReadKey();
                return;
            }

            Equipment existingEquipment = searchResult.Data!;

            Console.WriteLine($"Current Name: {existingEquipment.Name}");
            Console.Write("New Name: ");

            string newName = Console.ReadLine() ?? "";

            Console.WriteLine($"Current Price: {existingEquipment.DailyRentalPrice}");
            Console.Write("New Daily Price: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal newPrice))
            {
                Console.WriteLine("Invalid price!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Equipment Types:");

            foreach (var type in Enum.GetValues<EquimpentType>())
            {
                Console.WriteLine($"{(int)type} - {type}");
            }

            Console.Write("New Equipment Type: ");

            if (!Enum.TryParse(
                Console.ReadLine(),
                true,
                out EquimpentType newType))
            {
                Console.WriteLine("Invalid equipment type!");
                Console.ReadKey();
                return;
            }

            Equipment updatedEquipment = new Equipment
            {
                Id = existingEquipment.Id,
                Name = newName,
                DailyRentalPrice = newPrice,
                EquipmentType = newType,
                EquipmentStatus = existingEquipment.EquipmentStatus,

            };

            var result = _equipmentService.UpdateEquipmnet(updatedEquipment);

            Console.WriteLine(result.Message);
            Console.ReadKey();
        }
        static void Usermanagement(User currentUser)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("========== User Management ==========");
                Console.WriteLine("1. Show All Users");
                Console.WriteLine("2. Search User By Phone Number");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            var result = _userService.GetAllUsers(currentUser);

                            if (!result.IsSuccess)
                            {
                                Console.WriteLine(result.Message);
                                break;
                            }

                            Console.WriteLine("\n========== Users ==========");

                            foreach (User user in result.Data!)
                            {
                                Console.WriteLine($"ID: {user.Id}");
                                Console.WriteLine($"Name: {user.FisrtName} {user.LastName}");
                                Console.WriteLine($"Username: {user.UserName}");
                                Console.WriteLine($"Phone: {user.PhoneNumber}");
                                Console.WriteLine("--------------------------------");
                            }

                            break;
                        }

                    case "2":
                        {
                            Console.Write("Enter Phone Number: ");
                            string? phoneNumber = Console.ReadLine();

                            var result = _userService.GetUserByPhoneNumber(
                                phoneNumber ?? "",
                                currentUser);

                            if (!result.IsSuccess)
                            {
                                Console.WriteLine(result.Message);
                                break;
                            }

                            User user = result.Data!;

                            Console.WriteLine("\n========== User Found ==========");
                            Console.WriteLine($"ID: {user.Id}");
                            Console.WriteLine($"Name: {user.FisrtName} {user.LastName}");
                            Console.WriteLine($"Username: {user.UserName}");
                            Console.WriteLine($"Phone: {user.PhoneNumber}");

                            break;
                        }

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid selection!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
        static void Rentalmanagement(User currentUser)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("========== Rental Management ==========");
                Console.WriteLine("1. Show Active Rentals");
                Console.WriteLine("2. Return Equipment");
                Console.WriteLine("0. Back");
                Console.Write("Select: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            var result = _rentalService.GetAllRentals(currentUser);

                            if (!result.IsSuccess)
                            {
                                Console.WriteLine(result.Message);
                                break;
                            }

                            Console.WriteLine("\n========== Active Rentals ==========");

                            foreach (Rental rental in result.Data!)
                            {
                                Console.WriteLine($"Rental ID: {rental.Id}");
                                Console.WriteLine($"User ID: {rental.UserId}");
                                Console.WriteLine($"Equipment ID: {rental.EquipmentId}");
                                Console.WriteLine($"Start Date: {rental.StartDate}");
                                Console.WriteLine($"Expected Return: {rental.ExpectedRentalDate}");
                                Console.WriteLine($"Rental Days: {rental.RentalDays}");
                                Console.WriteLine($"Total Price: {rental.TotalPrice:N0}");
                                Console.WriteLine($"Status: {rental.RentalStatus}");
                                Console.WriteLine("--------------------------------");
                            }

                            break;
                        }

                    case "2":
                        {
                            Console.Write("Enter Rental ID: ");
                            string? input = Console.ReadLine();

                            if (!Guid.TryParse(input, out Guid rentalId))
                            {
                                Console.WriteLine("Invalid Rental ID!");
                                break;
                            }

                            var result = _rentalService.ReturnEquipment(
                                rentalId,
                                currentUser);

                            Console.WriteLine(result.Message);

                            break;
                        }

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid selection!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
        static void Revenue(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("========== Rental Revenue ==========");

            var result = _rentalService.GetTotalRevenue(currentUser);

            if (!result.IsSuccess)
            {
                Console.WriteLine(result.Message);
            }
            else
            {
                Console.WriteLine($"Total Revenue: {result.Data:N0} Toman");
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }
        static bool Register()
        {
            Console.Clear();

            Console.WriteLine("=========== Register ===========");

            Console.Write("First Name: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Last Name: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Phone Number: ");
            string phoneNumber = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            User newUser = new User
            {
                FisrtName = firstName,
                LastName = lastName,
                PhoneNumber = phoneNumber,
                Email = email,
                UserName = username,
                Password = password,
                Role = UserRole.Customer
            };

            var result = _authService.Register(newUser);

            Console.WriteLine();
            Console.WriteLine(result.Message);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();

            return result.IsSuccess;
        }
        static void AdminMenu(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("=========== Admin Panel ===========");
            Console.WriteLine($"Welcome {currentUser.FisrtName}");

            Console.WriteLine("1. Manage Equipments");
            Console.WriteLine("2. Manage Users");
            Console.WriteLine("3. Manage Rentals");
            Console.WriteLine("4. View Total Revenue");
            Console.WriteLine("5. Logout");

            Console.Write("Select: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    EquipmentManagementMenu(currentUser);
                    break;

                case "2":
                    Usermanagement(currentUser);
                    break;

                case "3":
                    Rentalmanagement(currentUser);
                    break;

                case "4":
                    Revenue(currentUser);
                    break;

                case "5":
                    MainMenu();
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    AdminMenu(currentUser);
                    break;
            }
        }

        static void UserMenu(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("=========== User Panel ===========");
            Console.WriteLine($"Welcome {currentUser.FisrtName}");

            Console.WriteLine("1. Available Equipments ");
            Console.WriteLine("2. Create Rental");
            Console.WriteLine("3. My ActiveRentals");
            Console.WriteLine("4. My Rental History");
            Console.WriteLine("5. Logout");
            Console.WriteLine("6.ReturnToMainMenu");

            Console.Write("Select: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AvailableEquipments(currentUser);
                    break;

                case "2":
                    CreateRental(currentUser);
                    break;

                case "3":
                    GetMyActiveRentals(currentUser);
                    break;

                case "4":
                    GetMyRentalHistory(currentUser);
                    break;

                case "5":
                    LoginMenu();
                    return;
                case "6":
                    MainMenu();
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    UserMenu(currentUser);
                    return;

            }
        }

        static void GetMyRentalHistory(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("=========== My Rental History ===========");

            var result = _rentalService.GetUserRentals(currentUser.Id);

            if (!result.IsSuccess)
            {
                Console.WriteLine(result.Message);
                Console.ReadKey();
                UserMenu(currentUser);
                return;
            }
            if (result.Data!.Count == 0)
            {
                Console.WriteLine("You don't have any rental history.");
            }
            else
            {
                foreach (var rental in result.Data)
                {
                    Console.WriteLine($"Rental ID: {rental.Id}");
                    Console.WriteLine($"Equipment ID: {rental.EquipmentId}");
                    Console.WriteLine($"Start Date: {rental.StartDate}");
                    Console.WriteLine($"Expected Return: {rental.ExpectedRentalDate}");
                    Console.WriteLine($"Actual Return: {rental.ActualRentalDate}");
                    Console.WriteLine($"Total Price: {rental.TotalPrice}");
                    Console.WriteLine($"Status: {rental.RentalStatus}");
                    Console.WriteLine("------------------------------------");
                }
            }

            Console.ReadKey();
            UserMenu(currentUser);
        }

        static void GetMyActiveRentals(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("=========== My Active Rentals ===========");

            var result = _rentalService.GetUserRentals(currentUser.Id);

            if (!result.IsSuccess)
            {
                Console.WriteLine(result.Message);
                Console.ReadKey();
                UserMenu(currentUser);
                return;
            }
            var activeRentals = result.Data!
        .Where(r => r.RentalStatus == RentalStatus.Active)
        .ToList();

            if (activeRentals.Count == 0)
            {
                Console.WriteLine("You don't have any active rentals.");
            }
            else
            {
                foreach (var rental in activeRentals)
                {
                    Console.WriteLine($"Rental ID: {rental.Id}");
                    Console.WriteLine($"Equipment ID: {rental.EquipmentId}");
                    Console.WriteLine($"Start Date: {rental.StartDate}");
                    Console.WriteLine($"Expected Return: {rental.ExpectedRentalDate}");
                    Console.WriteLine($"Total Price: {rental.TotalPrice}");
                    Console.WriteLine("------------------------------------");
                }
            }

            Console.ReadKey();
            UserMenu(currentUser);
        }

        static void CreateRental(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("=========== Create Rental ===========");

            var result = _equipmentService.GetAvailableEquipmnet(new Equipment());

            if (!result.IsSuccess)
            {
                Console.WriteLine(result.Message);
                Console.ReadKey();
                UserMenu(currentUser);
                return;
            }
            foreach (var equipment in result.Data!)
            {
                Console.WriteLine($"ID: {equipment.Id}");
                Console.WriteLine($"Name: {equipment.Name}");
                Console.WriteLine($"Daily Price: {equipment.DailyRentalPrice}");
                Console.WriteLine("------------------------------------");
            }

            Console.Write("Enter Equipment ID: ");

            if (!Guid.TryParse(Console.ReadLine(), out Guid equipmentId))
            {
                Console.WriteLine("Invalid Equipment ID!");
                Console.ReadKey();
                UserMenu(currentUser);
                return;
            }
            Console.Write("Enter Rental Days: ");

            if (!int.TryParse(Console.ReadLine(), out int rentalDays) || rentalDays <= 0)
            {
                Console.WriteLine("Invalid rental days!");
                Console.ReadKey();
                UserMenu(currentUser);
                return;
            }
            var rentalResult = _rentalService.RentEquipment(
       currentUser.Id,
       equipmentId,
       rentalDays
   );

            Console.WriteLine(rentalResult.Message);

            Console.ReadKey();
            UserMenu(currentUser);
        }

        static void AvailableEquipments(User currentUser)
        {
            Console.Clear();

            Console.WriteLine("=========== Available Equipments ===========");

            var result = _equipmentService.GetAvailableEquipmnet(new Equipment());

            if (!result.IsSuccess)
            {
                Console.WriteLine(result.Message);
                Console.ReadKey();
                return;
            }

            foreach (var equipment in result.Data!)
            {
                Console.WriteLine($"ID: {equipment.Id}");
                Console.WriteLine($"Name: {equipment.Name}");
                Console.WriteLine($"Type: {equipment.EquipmentType}");
                Console.WriteLine($"Daily Price: {equipment.DailyRentalPrice}");
                Console.WriteLine("------------------------------------");
            }
            Console.WriteLine("Press any key to return...");
            Console.ReadKey();

            UserMenu(currentUser);
        }


    }
}
