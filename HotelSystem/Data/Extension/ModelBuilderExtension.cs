using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Extension
{
    public static class ModelBuilderExtension
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            SeedEmployees(modelBuilder);
            SeedGuests(modelBuilder);
            SeedRooms(modelBuilder);
            SeedConferenceHalls(modelBuilder);
            SeedServices(modelBuilder);
            SeedGroups(modelBuilder);
            SeedReservations(modelBuilder);
            SeedKeyCards(modelBuilder);
            SeedPayments(modelBuilder);
            SeedReservationServices(modelBuilder);
            SeedCleanings(modelBuilder);
            SeedMaintenanceRequests(modelBuilder);
            SeedWorkShifts(modelBuilder);
        }

        private static void SeedEmployees(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FirstName = "Олена",
                    LastName = "Коваленко",
                    PhoneNumber = "+380501234567",
                    Email = "olena.kovalenko@hotel.com",
                    Position = "Менеджер",
                    Status = "Активний",
                    HireDate = new DateTime(2020, 1, 15)
                },
                new Employee
                {
                    Id = 2,
                    FirstName = "Іван",
                    LastName = "Петренко",
                    PhoneNumber = "+380502345678",
                    Email = "ivan.petrenko@hotel.com",
                    Position = "Покоївка",
                    Status = "Активний",
                    HireDate = new DateTime(2021, 3, 20)
                },
                new Employee
                {
                    Id = 3,
                    FirstName = "Марія",
                    LastName = "Сидоренко",
                    PhoneNumber = "+380503456789",
                    Email = "maria.sydorenko@hotel.com",
                    Position = "Технік",
                    Status = "Активний",
                    HireDate = new DateTime(2019, 6, 10)
                },
                new Employee
                {
                    Id = 4,
                    FirstName = "Андрій",
                    LastName = "Мельник",
                    PhoneNumber = "+380504567890",
                    Email = "andriy.melnyk@hotel.com",
                    Position = "Покоївка",
                    Status = "Активний",
                    HireDate = new DateTime(2022, 2, 1)
                },
                new Employee
                {
                    Id = 5,
                    FirstName = "Наталія",
                    LastName = "Шевченко",
                    PhoneNumber = "+380505678901",
                    Email = "natalia.shevchenko@hotel.com",
                    Position = "Адміністратор",
                    Status = "Активний",
                    HireDate = new DateTime(2020, 9, 15)
                },
                new Employee
                {
                    Id = 6,
                    FirstName = "Дмитро",
                    LastName = "Бондаренко",
                    PhoneNumber = "+380506789012",
                    Email = "dmytro.bondarenko@hotel.com",
                    Position = "Технік",
                    Status = "Активний",
                    HireDate = new DateTime(2021, 7, 1)
                },
                new Employee
                {
                    Id = 7,
                    FirstName = "Юлія",
                    LastName = "Кравченко",
                    PhoneNumber = "+380507890123",
                    Email = "yulia.kravchenko@hotel.com",
                    Position = "Покоївка",
                    Status = "Неактивний",
                    HireDate = new DateTime(2023, 1, 10)
                }
            );
        }

        private static void SeedGuests(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Guest>().HasData(
                new Guest
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Smith",
                    PhoneNumber = "+441234567890",
                    Email = "john.smith@email.com",
                    PassportDetails = "AB1234567",
                    Country = "United Kingdom",
                    Status = "VIP"
                },
                new Guest
                {
                    Id = 2,
                    FirstName = "Анна",
                    LastName = "Бойко",
                    PhoneNumber = "+380671234567",
                    Email = "anna.boyko@email.com",
                    PassportDetails = "КА1234567",
                    Country = "Україна",
                    Status = "Звичайний"
                },
                new Guest
                {
                    Id = 3,
                    FirstName = "Michael",
                    LastName = "Johnson",
                    PhoneNumber = "+12025551234",
                    Email = "michael.johnson@email.com",
                    PassportDetails = "US9876543",
                    Country = "USA",
                    Status = "Звичайний"
                },
                new Guest
                {
                    Id = 4,
                    FirstName = "Олександр",
                    LastName = "Ткаченко",
                    PhoneNumber = "+380682345678",
                    Email = "oleksandr.tkachenko@email.com",
                    PassportDetails = "КВ2345678",
                    Country = "Україна",
                    Status = "VIP"
                },
                new Guest
                {
                    Id = 5,
                    FirstName = "Sophie",
                    LastName = "Martin",
                    PhoneNumber = "+33612345678",
                    Email = "sophie.martin@email.com",
                    PassportDetails = "FR5678901",
                    Country = "France",
                    Status = "Звичайний"
                },
                new Guest
                {
                    Id = 6,
                    FirstName = "Hans",
                    LastName = "Mueller",
                    PhoneNumber = "+491234567890",
                    Email = "hans.mueller@email.com",
                    PassportDetails = "DE8765432",
                    Country = "Germany",
                    Status = "VIP"
                },
                new Guest
                {
                    Id = 7,
                    FirstName = "Катерина",
                    LastName = "Лисенко",
                    PhoneNumber = "+380933456789",
                    Email = "kateryna.lysenko@email.com",
                    PassportDetails = "КС3456789",
                    Country = "Україна",
                    Status = "Звичайний"
                },
                new Guest
                {
                    Id = 8,
                    FirstName = "Emily",
                    LastName = "Brown",
                    PhoneNumber = "+61412345678",
                    Email = "emily.brown@email.com",
                    PassportDetails = "AU1122334",
                    Country = "Australia",
                    Status = "Звичайний"
                }
            );
        }

        private static void SeedRooms(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasData(
                new Room
                {
                    Id = 1,
                    RoomNumber = "101",
                    Floor = 1,
                    Type = "Стандартний",
                    Description = "Затишний номер з видом на місто",
                    MaxGuests = 2,
                    Characteristics = "Двоспальне ліжко, Wi-Fi, телевізор, кондиціонер",
                    Status = "Вільний",
                    PricePerDay = 1500m
                },
                new Room
                {
                    Id = 2,
                    RoomNumber = "102",
                    Floor = 1,
                    Type = "Стандартний",
                    Description = "Комфортний номер для двох",
                    MaxGuests = 2,
                    Characteristics = "Дві односпальні ліжка, Wi-Fi, телевізор, міні-бар",
                    Status = "Зайнятий",
                    PricePerDay = 1600m
                },
                new Room
                {
                    Id = 3,
                    RoomNumber = "201",
                    Floor = 2,
                    Type = "Люкс",
                    Description = "Просторий люкс з окремою вітальнею",
                    MaxGuests = 4,
                    Characteristics = "Кінг-сайз ліжко, вітальня, міні-кухня, джакузі, балкон",
                    Status = "Вільний",
                    PricePerDay = 3500m
                },
                new Room
                {
                    Id = 4,
                    RoomNumber = "202",
                    Floor = 2,
                    Type = "Сімейний",
                    Description = "Ідеальний для сім'ї",
                    MaxGuests = 4,
                    Characteristics = "Двоспальне ліжко, диван-ліжко, дві ванні кімнати",
                    Status = "Зайнятий",
                    PricePerDay = 2500m
                },
                new Room
                {
                    Id = 5,
                    RoomNumber = "301",
                    Floor = 3,
                    Type = "Президентський",
                    Description = "Найкращий номер готелю",
                    MaxGuests = 6,
                    Characteristics = "2 спальні, вітальня, їдальня, кухня, 3 ванні, тераса",
                    Status = "Вільний",
                    PricePerDay = 8000m
                },
                new Room
                {
                    Id = 6,
                    RoomNumber = "103",
                    Floor = 1,
                    Type = "Стандартний",
                    Description = "Економ варіант",
                    MaxGuests = 2,
                    Characteristics = "Двоспальне ліжко, Wi-Fi, телевізор",
                    Status = "На ремонті",
                    PricePerDay = 1400m
                },
                new Room
                {
                    Id = 7,
                    RoomNumber = "203",
                    Floor = 2,
                    Type = "Стандартний",
                    Description = "Комфортний номер з видом на парк",
                    MaxGuests = 2,
                    Characteristics = "Двоспальне ліжко, Wi-Fi, телевізор, міні-бар, балкон",
                    Status = "Вільний",
                    PricePerDay = 1700m
                },
                new Room
                {
                    Id = 8,
                    RoomNumber = "204",
                    Floor = 2,
                    Type = "Люкс",
                    Description = "Розкішний номер для особливих гостей",
                    MaxGuests = 3,
                    Characteristics = "Кінг-сайз ліжко, вітальня, робоче місце, джакузі",
                    Status = "Вільний",
                    PricePerDay = 3800m
                }
            );
        }

        private static void SeedConferenceHalls(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ConferenceHall>().HasData(
                new ConferenceHall
                {
                    Id = 1,
                    HallName = "Київська зала",
                    Capacity = 50,
                    Description = "Сучасна конференц-зала для бізнес-заходів",
                    Equipment = "Проектор, екран, звукова система, мікрофони, Wi-Fi",
                    RentalCost = 5000m,
                    Status = "Вільний"
                },
                new ConferenceHall
                {
                    Id = 2,
                    HallName = "Львівська зала",
                    Capacity = 30,
                    Description = "Затишна зала для нарад та презентацій",
                    Equipment = "Телевізор, відеоконференц-зв'язок, флипчарт",
                    RentalCost = 3000m,
                    Status = "Вільний"
                },
                new ConferenceHall
                {
                    Id = 3,
                    HallName = "Одеська зала",
                    Capacity = 100,
                    Description = "Велика зала для конференцій та семінарів",
                    Equipment = "2 проектори, сцена, професійна звукова система, освітлення",
                    RentalCost = 10000m,
                    Status = "Вільний"
                },
                new ConferenceHall
                {
                    Id = 4,
                    HallName = "Харківська зала",
                    Capacity = 20,
                    Description = "Мала переговорна кімната",
                    Equipment = "Телевізор, Wi-Fi, дошка для маркерів",
                    RentalCost = 2000m,
                    Status = "Вільний"
                }
            );
        }

        private static void SeedServices(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    Name = "Сніданок у номер",
                    Description = "Доставка сніданку безпосередньо до номеру",
                    ExecutionTime = "30-45 хвилин",
                    Status = "Доступна",
                    Price = 350m
                },
                new Service
                {
                    Id = 2,
                    Name = "Прання білизни",
                    Description = "Професійне прання та прасування",
                    ExecutionTime = "24 години",
                    Status = "Доступна",
                    Price = 250m
                },
                new Service
                {
                    Id = 3,
                    Name = "Трансфер з/до аеропорту",
                    Description = "Комфортабельний трансфер",
                    ExecutionTime = "За розкладом",
                    Status = "Доступна",
                    Price = 800m
                },
                new Service
                {
                    Id = 4,
                    Name = "Масаж",
                    Description = "Розслаблюючий масаж від професіонала",
                    ExecutionTime = "60 хвилин",
                    Status = "Доступна",
                    Price = 1200m
                },
                new Service
                {
                    Id = 5,
                    Name = "Екскурсія по місту",
                    Description = "Пізнавальна екскурсія з гідом",
                    ExecutionTime = "3-4 години",
                    Status = "Доступна",
                    Price = 1500m
                },
                new Service
                {
                    Id = 6,
                    Name = "Прокат автомобіля",
                    Description = "Оренда автомобіля на день",
                    ExecutionTime = "24 години",
                    Status = "Доступна",
                    Price = 2000m
                },
                new Service
                {
                    Id = 7,
                    Name = "Послуги няні",
                    Description = "Професійна няня для дітей",
                    ExecutionTime = "За домовленістю",
                    Status = "Доступна",
                    Price = 500m
                },
                new Service
                {
                    Id = 8,
                    Name = "Обід у номер",
                    Description = "Доставка обіду з ресторану",
                    ExecutionTime = "30-45 хвилин",
                    Status = "Недоступна",
                    Price = 450m
                }
            );
        }

        private static void SeedGroups(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Group>().HasData(
                new Group
                {
                    Id = 1,
                    GroupName = "IT Conference 2024",
                    NumberOfPeople = 80,
                    Status = "Активний",
                    TechnicalRequirements = "Високошвидкісний інтернет, проекційне обладнання",
                    EventStartTime = new DateTime(2024, 12, 1, 9, 0, 0),
                    EventEndTime = new DateTime(2024, 12, 3, 18, 0, 0),
                    ConferenceHallId = 3,
                    OrganizerGuestId = 4
                },
                new Group
                {
                    Id = 2,
                    GroupName = "Весільна група Smith",
                    NumberOfPeople = 25,
                    Status = "Активний",
                    TechnicalRequirements = "Музичне обладнання, освітлення",
                    EventStartTime = new DateTime(2024, 11, 20, 14, 0, 0),
                    EventEndTime = new DateTime(2024, 11, 22, 12, 0, 0),
                    ConferenceHallId = null,
                    OrganizerGuestId = 1
                },
                new Group
                {
                    Id = 3,
                    GroupName = "Корпоратив Deutsche Bank",
                    NumberOfPeople = 45,
                    Status = "Підтверджений",
                    TechnicalRequirements = "Проектор, звукова система, кейтеринг",
                    EventStartTime = new DateTime(2024, 12, 15, 18, 0, 0),
                    EventEndTime = new DateTime(2024, 12, 15, 23, 0, 0),
                    ConferenceHallId = 1,
                    OrganizerGuestId = 6
                }
            );
        }

        private static void SeedReservations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reservation>().HasData(
                // Завершене бронювання
                new Reservation
                {
                    Id = 1,
                    CheckInDate = new DateTime(2024, 11, 1),
                    CheckOutDate = new DateTime(2024, 11, 5),
                    TariffType = "Не гнучкий",
                    Status = "Завершене",
                    GuestCount = 2,
                    SpecialRequests = "Потрібен дитячий ліжко",
                    BookingSource = "Booking.com",
                    GuestId = 2,
                    RoomId = 2,
                    GroupId = null
                },
                // Активне бронювання - група Smith
                new Reservation
                {
                    Id = 2,
                    CheckInDate = new DateTime(2024, 11, 20),
                    CheckOutDate = new DateTime(2024, 11, 22),
                    TariffType = "Гнучкий",
                    Status = "Активне",
                    GuestCount = 2,
                    SpecialRequests = "Пізній check-in",
                    BookingSource = "Онлайн",
                    GuestId = 1,
                    RoomId = 3,
                    GroupId = 2
                },
                // Майбутнє бронювання - IT Conference
                new Reservation
                {
                    Id = 3,
                    CheckInDate = new DateTime(2024, 12, 1),
                    CheckOutDate = new DateTime(2024, 12, 3),
                    TariffType = "Не гнучкий",
                    Status = "Підтверджене",
                    GuestCount = 1,
                    SpecialRequests = "",
                    BookingSource = "Телефон",
                    GuestId = 4,
                    RoomId = 1,
                    GroupId = 1
                },
                // Активне бронювання
                new Reservation
                {
                    Id = 4,
                    CheckInDate = new DateTime(2024, 11, 18),
                    CheckOutDate = new DateTime(2024, 11, 25),
                    TariffType = "Гнучкий",
                    Status = "Активне",
                    GuestCount = 4,
                    SpecialRequests = "Необхідна дієтична їжа",
                    BookingSource = "Онлайн",
                    GuestId = 5,
                    RoomId = 4,
                    GroupId = null
                },
                // Скасоване бронювання
                new Reservation
                {
                    Id = 5,
                    CheckInDate = new DateTime(2024, 11, 10),
                    CheckOutDate = new DateTime(2024, 11, 12),
                    TariffType = "Гнучкий",
                    Status = "Скасовано",
                    GuestCount = 1,
                    SpecialRequests = "",
                    BookingSource = "Booking.com",
                    GuestId = 3,
                    RoomId = 7,
                    GroupId = null
                },
                // Майбутнє бронювання VIP
                new Reservation
                {
                    Id = 6,
                    CheckInDate = new DateTime(2024, 12, 10),
                    CheckOutDate = new DateTime(2024, 12, 17),
                    TariffType = "Не гнучкий",
                    Status = "Підтверджене",
                    GuestCount = 2,
                    SpecialRequests = "Пізній check-out, шампанське в номері",
                    BookingSource = "Телефон",
                    GuestId = 6,
                    RoomId = 5,
                    GroupId = 3
                },
                // Активне бронювання
                new Reservation
                {
                    Id = 7,
                    CheckInDate = new DateTime(2024, 11, 22),
                    CheckOutDate = new DateTime(2024, 11, 28),
                    TariffType = "Гнучкий",
                    Status = "Підтверджене",
                    GuestCount = 2,
                    SpecialRequests = "Високий поверх",
                    BookingSource = "Онлайн",
                    GuestId = 7,
                    RoomId = 8,
                    GroupId = null
                },
                // Завершене бронювання
                new Reservation
                {
                    Id = 8,
                    CheckInDate = new DateTime(2024, 10, 15),
                    CheckOutDate = new DateTime(2024, 10, 20),
                    TariffType = "Не гнучкий",
                    Status = "Завершене",
                    GuestCount = 1,
                    SpecialRequests = "Ранній check-in",
                    BookingSource = "Телефон",
                    GuestId = 8,
                    RoomId = 7,
                    GroupId = null
                }
            );
        }

        private static void SeedKeyCards(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KeyCard>().HasData(
                // Завершене бронювання - неактивна
                new KeyCard
                {
                    Id = 1,
                    CardCode = "KC-102-2024-001",
                    Status = "Неактивний",
                    RoomId = 2,
                    GuestId = 2,
                    ActivationDate = new DateTime(2024, 11, 1),
                    ExpiryDate = new DateTime(2024, 11, 5)
                },
                // Активне бронювання Smith
                new KeyCard
                {
                    Id = 2,
                    CardCode = "KC-201-2024-002",
                    Status = "Активний",
                    RoomId = 3,
                    GuestId = 1,
                    ActivationDate = new DateTime(2024, 11, 20),
                    ExpiryDate = new DateTime(2024, 11, 22)
                },
                // Майбутнє бронювання IT Conference
                new KeyCard
                {
                    Id = 3,
                    CardCode = "KC-101-2024-003",
                    Status = "Неактивний",
                    RoomId = 1,
                    GuestId = 4,
                    ActivationDate = new DateTime(2024, 12, 1),
                    ExpiryDate = new DateTime(2024, 12, 3)
                },
                // Активне бронювання Sophie Martin
                new KeyCard
                {
                    Id = 4,
                    CardCode = "KC-202-2024-004",
                    Status = "Активний",
                    RoomId = 4,
                    GuestId = 5,
                    ActivationDate = new DateTime(2024, 11, 18),
                    ExpiryDate = new DateTime(2024, 11, 25)
                },
                // Майбутнє бронювання VIP
                new KeyCard
                {
                    Id = 5,
                    CardCode = "KC-301-2024-005",
                    Status = "Неактивний",
                    RoomId = 5,
                    GuestId = 6,
                    ActivationDate = new DateTime(2024, 12, 10),
                    ExpiryDate = new DateTime(2024, 12, 17)
                },
                // Майбутнє бронювання
                new KeyCard
                {
                    Id = 6,
                    CardCode = "KC-204-2024-006",
                    Status = "Неактивний",
                    RoomId = 8,
                    GuestId = 7,
                    ActivationDate = new DateTime(2024, 11, 22),
                    ExpiryDate = new DateTime(2024, 11, 28)
                },
                // Втрачена картка - для заміни
                new KeyCard
                {
                    Id = 7,
                    CardCode = "KC-102-2024-001-OLD",
                    Status = "Втрачена",
                    RoomId = 2,
                    GuestId = 2,
                    ActivationDate = new DateTime(2024, 11, 1),
                    ExpiryDate = new DateTime(2024, 11, 3)
                },
                // Завершене бронювання
                new KeyCard
                {
                    Id = 8,
                    CardCode = "KC-203-2024-007",
                    Status = "Неактивний",
                    RoomId = 7,
                    GuestId = 8,
                    ActivationDate = new DateTime(2024, 10, 15),
                    ExpiryDate = new DateTime(2024, 10, 20)
                }
            );
        }

        private static void SeedPayments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>().HasData(
                // Оплата за завершене бронювання
                new Payment
                {
                    Id = 1,
                    OperationType = "Оплата проживання",
                    Amount = 6400m,
                    PaymentMethod = "Карта",
                    Currency = "UAH",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 1, 14, 30, 0),
                    ReservationId = 1,
                    GuestId = 2
                },
                // Передоплата за групу Smith
                new Payment
                {
                    Id = 2,
                    OperationType = "Передоплата",
                    Amount = 3500m,
                    PaymentMethod = "Карта",
                    Currency = "GBP",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 15, 10, 0, 0),
                    ReservationId = 2,
                    GuestId = 1
                },
                // Передоплата IT Conference
                new Payment
                {
                    Id = 3,
                    OperationType = "Передоплата",
                    Amount = 1500m,
                    PaymentMethod = "Готівка",
                    Currency = "UAH",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 25, 16, 45, 0),
                    ReservationId = 3,
                    GuestId = 4
                },
                // Оплата послуг Sophie Martin
                new Payment
                {
                    Id = 4,
                    OperationType = "Оплата послуг",
                    Amount = 2400m,
                    PaymentMethod = "Карта",
                    Currency = "EUR",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 19, 12, 20, 0),
                    ReservationId = 4,
                    GuestId = 5
                },
                // Повернення за скасоване бронювання
                new Payment
                {
                    Id = 5,
                    OperationType = "Повернення коштів",
                    Amount = 1700m,
                    PaymentMethod = "Карта",
                    Currency = "USD",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 8, 9, 15, 0),
                    ReservationId = 5,
                    GuestId = 3
                },
                // Повна оплата VIP бронювання
                new Payment
                {
                    Id = 6,
                    OperationType = "Оплата проживання",
                    Amount = 56000m,
                    PaymentMethod = "Банківський переказ",
                    Currency = "UAH",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 12, 1, 11, 0, 0),
                    ReservationId = 6,
                    GuestId = 6
                },
                // Оплата за завершене бронювання
                new Payment
                {
                    Id = 7,
                    OperationType = "Оплата проживання",
                    Amount = 8500m,
                    PaymentMethod = "Карта",
                    Currency = "UAH",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 10, 20, 11, 0, 0),
                    ReservationId = 8,
                    GuestId = 8
                },
                // Невдала транзакція
                new Payment
                {
                    Id = 8,
                    OperationType = "Оплата проживання",
                    Amount = 10200m,
                    PaymentMethod = "Карта",
                    Currency = "UAH",
                    TransactionStatus = "Відхилено",
                    TransactionTime = new DateTime(2024, 11, 22, 15, 30, 0),
                    ReservationId = 7,
                    GuestId = 7
                }
            );
        }

        private static void SeedReservationServices(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ReservationService>().HasData(
                // Послуги для завершеного бронювання #1
                new ReservationService
                {
                    Id = 1,
                    ReservationId = 1,
                    ServiceId = 1,
                    ServiceDate = new DateTime(2024, 11, 2),
                    Quantity = 2
                },
                new ReservationService
                {
                    Id = 2,
                    ReservationId = 1,
                    ServiceId = 2,
                    ServiceDate = new DateTime(2024, 11, 3),
                    Quantity = 1
                },
                // Послуги для активного бронювання Smith #2
                new ReservationService
                {
                    Id = 3,
                    ReservationId = 2,
                    ServiceId = 3,
                    ServiceDate = new DateTime(2024, 11, 20),
                    Quantity = 1
                },
                new ReservationService
                {
                    Id = 4,
                    ReservationId = 2,
                    ServiceId = 1,
                    ServiceDate = new DateTime(2024, 11, 21),
                    Quantity = 2
                },
                // Послуги для активного бронювання Sophie Martin #4
                new ReservationService
                {
                    Id = 5,
                    ReservationId = 4,
                    ServiceId = 4,
                    ServiceDate = new DateTime(2024, 11, 19),
                    Quantity = 2
                },
                new ReservationService
                {
                    Id = 6,
                    ReservationId = 4,
                    ServiceId = 5,
                    ServiceDate = new DateTime(2024, 11, 20),
                    Quantity = 1
                },
                new ReservationService
                {
                    Id = 7,
                    ReservationId = 4,
                    ServiceId = 1,
                    ServiceDate = new DateTime(2024, 11, 19),
                    Quantity = 4
                },
                // Послуги для VIP бронювання #6
                new ReservationService
                {
                    Id = 8,
                    ReservationId = 6,
                    ServiceId = 3,
                    ServiceDate = new DateTime(2024, 12, 10),
                    Quantity = 1
                },
                new ReservationService
                {
                    Id = 9,
                    ReservationId = 6,
                    ServiceId = 6,
                    ServiceDate = new DateTime(2024, 12, 11),
                    Quantity = 7
                },
                new ReservationService
                {
                    Id = 10,
                    ReservationId = 6,
                    ServiceId = 4,
                    ServiceDate = new DateTime(2024, 12, 12),
                    Quantity = 2
                },
                // Послуги для завершеного бронювання #8
                new ReservationService
                {
                    Id = 11,
                    ReservationId = 8,
                    ServiceId = 1,
                    ServiceDate = new DateTime(2024, 10, 16),
                    Quantity = 1
                },
                new ReservationService
                {
                    Id = 12,
                    ReservationId = 8,
                    ServiceId = 2,
                    ServiceDate = new DateTime(2024, 10, 17),
                    Quantity = 2
                }
            );
        }

        private static void SeedCleanings(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cleaning>().HasData(
                // Завершене прибирання
                new Cleaning
                {
                    Id = 1,
                    CleaningType = "Повне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 15, 10, 0, 0),
                    CompletedTime = new DateTime(2024, 11, 15, 12, 30, 0),
                    Status = "Завершене",
                    HousekeeperId = 2,
                    RoomId = 1
                },
                // Заплановане щоденне прибирання
                new Cleaning
                {
                    Id = 2,
                    CleaningType = "Щоденне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 21, 11, 0, 0),
                    CompletedTime = null,
                    Status = "Заплановане",
                    HousekeeperId = 2,
                    RoomId = 2
                },
                // В процесі генеральне прибирання
                new Cleaning
                {
                    Id = 3,
                    CleaningType = "Генеральне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 20, 9, 0, 0),
                    CompletedTime = null,
                    Status = "В процесі",
                    HousekeeperId = 4,
                    RoomId = 3
                },
                // Завершене щоденне прибирання
                new Cleaning
                {
                    Id = 4,
                    CleaningType = "Щоденне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 19, 14, 0, 0),
                    CompletedTime = new DateTime(2024, 11, 19, 15, 0, 0),
                    Status = "Завершене",
                    HousekeeperId = 4,
                    RoomId = 4
                },
                // Прибирання після ремонту
                new Cleaning
                {
                    Id = 5,
                    CleaningType = "Генеральне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 25, 10, 0, 0),
                    CompletedTime = null,
                    Status = "Заплановане",
                    HousekeeperId = 2,
                    RoomId = 6
                },
                // Завершене прибирання
                new Cleaning
                {
                    Id = 6,
                    CleaningType = "Повне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 18, 13, 0, 0),
                    CompletedTime = new DateTime(2024, 11, 18, 15, 30, 0),
                    Status = "Завершене",
                    HousekeeperId = 4,
                    RoomId = 7
                },
                // Заплановане прибирання
                new Cleaning
                {
                    Id = 7,
                    CleaningType = "Щоденне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 21, 10, 0, 0),
                    CompletedTime = null,
                    Status = "Заплановане",
                    HousekeeperId = 2,
                    RoomId = 8
                },
                // Прибирання для вільного номеру
                new Cleaning
                {
                    Id = 8,
                    CleaningType = "Повне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 20, 14, 0, 0),
                    CompletedTime = new DateTime(2024, 11, 20, 16, 0, 0),
                    Status = "Завершене",
                    HousekeeperId = 2,
                    RoomId = 5
                }
            );
        }

        private static void SeedMaintenanceRequests(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MaintenanceRequest>().HasData(
                // В роботі - високий пріоритет
                new MaintenanceRequest
                {
                    Id = 1,
                    ProblemDescription = "Не працює кондиціонер",
                    Priority = "Високий",
                    Status = "В роботі",
                    CreatedTime = new DateTime(2024, 11, 19, 15, 30, 0),
                    ClosedTime = null,
                    RoomId = 2,
                    TechnicianId = 3,
                    GuestId = 2
                },
                // Відкрита заявка - середній пріоритет
                new MaintenanceRequest
                {
                    Id = 2,
                    ProblemDescription = "Протікає кран у ванній",
                    Priority = "Середній",
                    Status = "Відкрита",
                    CreatedTime = new DateTime(2024, 11, 20, 9, 15, 0),
                    ClosedTime = null,
                    RoomId = 4,
                    TechnicianId = null,
                    GuestId = 5
                },
                // Закрита заявка
                new MaintenanceRequest
                {
                    Id = 3,
                    ProblemDescription = "Потрібна заміна лампочки",
                    Priority = "Низький",
                    Status = "Закрита",
                    CreatedTime = new DateTime(2024, 11, 10, 18, 0, 0),
                    ClosedTime = new DateTime(2024, 11, 11, 10, 0, 0),
                    RoomId = 1,
                    TechnicianId = 3,
                    GuestId = null
                },
                // Капітальний ремонт - високий пріоритет
                new MaintenanceRequest
                {
                    Id = 4,
                    ProblemDescription = "Капітальний ремонт ванної кімнати",
                    Priority = "Високий",
                    Status = "В роботі",
                    CreatedTime = new DateTime(2024, 11, 5, 10, 0, 0),
                    ClosedTime = null,
                    RoomId = 6,
                    TechnicianId = 3,
                    GuestId = null
                },
                // Нова відкрита заявка
                new MaintenanceRequest
                {
                    Id = 5,
                    ProblemDescription = "Не працює телевізор",
                    Priority = "Середній",
                    Status = "Відкрита",
                    CreatedTime = new DateTime(2024, 11, 20, 16, 45, 0),
                    ClosedTime = null,
                    RoomId = 3,
                    TechnicianId = null,
                    GuestId = 1
                },
                // Закрита заявка - швидке вирішення
                new MaintenanceRequest
                {
                    Id = 6,
                    ProblemDescription = "Заміна батарейок у пульті",
                    Priority = "Низький",
                    Status = "Закрита",
                    CreatedTime = new DateTime(2024, 11, 18, 20, 0, 0),
                    ClosedTime = new DateTime(2024, 11, 18, 20, 30, 0),
                    RoomId = 7,
                    TechnicianId = 6,
                    GuestId = 8
                },
                // В роботі - електрика
                new MaintenanceRequest
                {
                    Id = 7,
                    ProblemDescription = "Проблеми з освітленням у ванній",
                    Priority = "Високий",
                    Status = "В роботі",
                    CreatedTime = new DateTime(2024, 11, 19, 22, 15, 0),
                    ClosedTime = null,
                    RoomId = 8,
                    TechnicianId = 6,
                    GuestId = 7
                },
                // Планова перевірка - закрита
                new MaintenanceRequest
                {
                    Id = 8,
                    ProblemDescription = "Планова перевірка систем безпеки",
                    Priority = "Низький",
                    Status = "Закрита",
                    CreatedTime = new DateTime(2024, 11, 1, 9, 0, 0),
                    ClosedTime = new DateTime(2024, 11, 1, 11, 0, 0),
                    RoomId = 5,
                    TechnicianId = 3,
                    GuestId = null
                }
            );
        }

        private static void SeedWorkShifts(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkShift>().HasData(
                // Завершена зміна - 15 листопада
                new WorkShift
                {
                    Id = 1,
                    ShiftDate = new DateTime(2024, 11, 15),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 2,
                    Floor = 1
                },
                new WorkShift
                {
                    Id = 2,
                    ShiftDate = new DateTime(2024, 11, 15),
                    ShiftType = "Денна",
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(0, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 4,
                    Floor = 2
                },
                new WorkShift
                {
                    Id = 3,
                    ShiftDate = new DateTime(2024, 11, 15),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 5,
                    Floor = null
                },
                // Завершена зміна - 19 листопада
                new WorkShift
                {
                    Id = 4,
                    ShiftDate = new DateTime(2024, 11, 19),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 4,
                    Floor = 2
                },
                new WorkShift
                {
                    Id = 5,
                    ShiftDate = new DateTime(2024, 11, 19),
                    ShiftType = "Денна",
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(0, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 3,
                    Floor = null
                },
                // Поточні зміни - 20 листопада
                new WorkShift
                {
                    Id = 6,
                    ShiftDate = new DateTime(2024, 11, 20),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "В процесі",
                    EmployeeId = 2,
                    Floor = 1
                },
                new WorkShift
                {
                    Id = 7,
                    ShiftDate = new DateTime(2024, 11, 20),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "В процесі",
                    EmployeeId = 4,
                    Floor = 2
                },
                new WorkShift
                {
                    Id = 8,
                    ShiftDate = new DateTime(2024, 11, 20),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "В процесі",
                    EmployeeId = 5,
                    Floor = null
                },
                // Заплановані зміни - 21 листопада
                new WorkShift
                {
                    Id = 9,
                    ShiftDate = new DateTime(2024, 11, 21),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Запланована",
                    EmployeeId = 2,
                    Floor = 1
                },
                new WorkShift
                {
                    Id = 10,
                    ShiftDate = new DateTime(2024, 11, 21),
                    ShiftType = "Денна",
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(0, 0, 0),
                    Status = "Запланована",
                    EmployeeId = 4,
                    Floor = 2
                },
                new WorkShift
                {
                    Id = 11,
                    ShiftDate = new DateTime(2024, 11, 21),
                    ShiftType = "Денна",
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(0, 0, 0),
                    Status = "Запланована",
                    EmployeeId = 6,
                    Floor = null
                },
                // Нічна зміна
                new WorkShift
                {
                    Id = 12,
                    ShiftDate = new DateTime(2024, 11, 20),
                    ShiftType = "Нічна",
                    StartTime = new TimeSpan(0, 0, 0),
                    EndTime = new TimeSpan(8, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 5,
                    Floor = null
                },
                new WorkShift
                {
                    Id = 13,
                    ShiftDate = new DateTime(2024, 11, 21),
                    ShiftType = "Нічна",
                    StartTime = new TimeSpan(0, 0, 0),
                    EndTime = new TimeSpan(8, 0, 0),
                    Status = "Запланована",
                    EmployeeId = 5,
                    Floor = null
                }
            );
        }
    }
}