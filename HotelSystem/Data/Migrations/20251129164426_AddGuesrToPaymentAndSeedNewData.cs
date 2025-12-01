using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGuesrToPaymentAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuestId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 2,
                column: "ScheduledTime",
                value: new DateTime(2024, 11, 21, 11, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 3,
                column: "ScheduledTime",
                value: new DateTime(2024, 11, 20, 9, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CompletedTime", "ScheduledTime" },
                values: new object[] { new DateTime(2024, 11, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 19, 14, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Cleanings",
                columns: new[] { "Id", "CleaningType", "CompletedTime", "HousekeeperId", "RoomId", "ScheduledTime", "Status" },
                values: new object[,]
                {
                    { 5, "Генеральне прибирання", null, 2, 6, new DateTime(2024, 11, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), "Заплановане" },
                    { 8, "Повне прибирання", new DateTime(2024, 11, 20, 16, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, new DateTime(2024, 11, 20, 14, 0, 0, 0, DateTimeKind.Unspecified), "Завершене" }
                });

            migrationBuilder.UpdateData(
                table: "ConferenceHalls",
                keyColumn: "Id",
                keyValue: 3,
                column: "Status",
                value: "Вільний");

            migrationBuilder.InsertData(
                table: "ConferenceHalls",
                columns: new[] { "Id", "Capacity", "Description", "Equipment", "HallName", "RentalCost", "Status" },
                values: new object[] { 4, 20, "Мала переговорна кімната", "Телевізор, Wi-Fi, дошка для маркерів", "Харківська зала", 2000m, "Вільний" });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "FirstName", "HireDate", "LastName", "PhoneNumber", "Position", "Status" },
                values: new object[,]
                {
                    { 6, "dmytro.bondarenko@hotel.com", "Дмитро", new DateTime(2021, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Бондаренко", "+380506789012", "Технік", "Активний" },
                    { 7, "yulia.kravchenko@hotel.com", "Юлія", new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Кравченко", "+380507890123", "Покоївка", "Неактивний" }
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Country", "Email", "FirstName", "LastName", "PassportDetails", "PhoneNumber", "Status" },
                values: new object[,]
                {
                    { 6, "Germany", "hans.mueller@email.com", "Hans", "Mueller", "DE8765432", "+491234567890", "VIP" },
                    { 7, "Україна", "kateryna.lysenko@email.com", "Катерина", "Лисенко", "КС3456789", "+380933456789", "Звичайний" },
                    { 8, "Australia", "emily.brown@email.com", "Emily", "Brown", "AU1122334", "+61412345678", "Звичайний" }
                });

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "ExpiryDate", "GuestId", "Status" },
                values: new object[] { new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Неактивний" });

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "GuestId", "Status" },
                values: new object[] { 1, "Активний" });

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 3,
                column: "GuestId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 4,
                column: "GuestId",
                value: 5);

            migrationBuilder.InsertData(
                table: "KeyCards",
                columns: new[] { "Id", "ActivationDate", "CardCode", "ExpiryDate", "GuestId", "RoomId", "Status" },
                values: new object[] { 7, new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-102-2024-001-OLD", new DateTime(2024, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, "Втрачена" });

            migrationBuilder.UpdateData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTime(2024, 11, 19, 15, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTime(2024, 11, 20, 9, 15, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.InsertData(
                table: "MaintenanceRequests",
                columns: new[] { "Id", "ClosedTime", "CreatedTime", "GuestId", "Priority", "ProblemDescription", "RoomId", "Status", "TechnicianId" },
                values: new object[,]
                {
                    { 5, null, new DateTime(2024, 11, 20, 16, 45, 0, 0, DateTimeKind.Unspecified), 1, "Середній", "Не працює телевізор", 3, "Відкрита", null },
                    { 8, new DateTime(2024, 11, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), null, "Низький", "Планова перевірка систем безпеки", 5, "Закрита", 3 }
                });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amount", "GuestId", "TransactionTime" },
                values: new object[] { 6400m, 2, new DateTime(2024, 11, 1, 14, 30, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amount", "Currency", "GuestId", "OperationType", "TransactionStatus" },
                values: new object[] { 3500m, "GBP", 1, "Передоплата", "Успішно" });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 3,
                column: "GuestId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Currency", "GuestId" },
                values: new object[] { "EUR", 5 });

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 1,
                column: "ServiceDate",
                value: new DateTime(2024, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 2,
                column: "ServiceDate",
                value: new DateTime(2024, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ReservationId", "ServiceDate", "ServiceId" },
                values: new object[] { 2, new DateTime(2024, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 });

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Quantity", "ServiceDate", "ServiceId" },
                values: new object[] { 2, new DateTime(2024, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 });

            migrationBuilder.InsertData(
                table: "ReservationServices",
                columns: new[] { "Id", "Quantity", "ReservationId", "ServiceDate", "ServiceId" },
                values: new object[,]
                {
                    { 6, 1, 4, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 7, 4, 4, new DateTime(2024, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CheckInDate", "CheckOutDate", "Status" },
                values: new object[] { new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Завершене" });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 2,
                column: "Status",
                value: "Активне");

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4,
                column: "Status",
                value: "Зайнятий");

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Characteristics", "Description", "Floor", "MaxGuests", "PricePerDay", "RoomNumber", "Status", "Type" },
                values: new object[,]
                {
                    { 7, "Двоспальне ліжко, Wi-Fi, телевізор, міні-бар, балкон", "Комфортний номер з видом на парк", 2, 2, 1700m, "203", "Вільний", "Стандартний" },
                    { 8, "Кінг-сайз ліжко, вітальня, робоче місце, джакузі", "Розкішний номер для особливих гостей", 2, 3, 3800m, "204", "Вільний", "Люкс" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "ExecutionTime", "Name", "Price", "Status" },
                values: new object[,]
                {
                    { 6, "Оренда автомобіля на день", "24 години", "Прокат автомобіля", 2000m, "Доступна" },
                    { 7, "Професійна няня для дітей", "За домовленістю", "Послуги няні", 500m, "Доступна" },
                    { 8, "Доставка обіду з ресторану", "30-45 хвилин", "Обід у номер", 450m, "Недоступна" }
                });

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EmployeeId", "Floor", "ShiftDate", "Status" },
                values: new object[] { 5, null, new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Завершена" });

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EndTime", "ShiftDate", "ShiftType", "StartTime", "Status" },
                values: new object[] { new TimeSpan(0, 16, 0, 0, 0), new DateTime(2024, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "Завершена" });

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "EmployeeId", "EndTime", "ShiftDate", "ShiftType", "StartTime" },
                values: new object[] { 3, new TimeSpan(0, 0, 0, 0, 0), new DateTime(2024, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Денна", new TimeSpan(0, 16, 0, 0, 0) });

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "EmployeeId", "Floor", "ShiftDate", "Status" },
                values: new object[] { 2, 1, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "В процесі" });

            migrationBuilder.InsertData(
                table: "WorkShifts",
                columns: new[] { "Id", "EmployeeId", "EndTime", "Floor", "ShiftDate", "ShiftType", "StartTime", "Status" },
                values: new object[,]
                {
                    { 7, 4, new TimeSpan(0, 16, 0, 0, 0), 2, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "В процесі" },
                    { 8, 5, new TimeSpan(0, 16, 0, 0, 0), null, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "В процесі" },
                    { 9, 2, new TimeSpan(0, 16, 0, 0, 0), 1, new DateTime(2024, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "Запланована" },
                    { 10, 4, new TimeSpan(0, 0, 0, 0, 0), 2, new DateTime(2024, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Денна", new TimeSpan(0, 16, 0, 0, 0), "Запланована" },
                    { 12, 5, new TimeSpan(0, 8, 0, 0, 0), null, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Нічна", new TimeSpan(0, 0, 0, 0, 0), "Завершена" },
                    { 13, 5, new TimeSpan(0, 8, 0, 0, 0), null, new DateTime(2024, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Нічна", new TimeSpan(0, 0, 0, 0, 0), "Запланована" }
                });

            migrationBuilder.InsertData(
                table: "Cleanings",
                columns: new[] { "Id", "CleaningType", "CompletedTime", "HousekeeperId", "RoomId", "ScheduledTime", "Status" },
                values: new object[,]
                {
                    { 6, "Повне прибирання", new DateTime(2024, 11, 18, 15, 30, 0, 0, DateTimeKind.Unspecified), 4, 7, new DateTime(2024, 11, 18, 13, 0, 0, 0, DateTimeKind.Unspecified), "Завершене" },
                    { 7, "Щоденне прибирання", null, 2, 8, new DateTime(2024, 11, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), "Заплановане" }
                });

            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "Id", "ConferenceHallId", "EventEndTime", "EventStartTime", "GroupName", "NumberOfPeople", "OrganizerGuestId", "Status", "TechnicalRequirements" },
                values: new object[] { 3, 1, new DateTime(2024, 12, 15, 23, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), "Корпоратив Deutsche Bank", 45, 6, "Підтверджений", "Проектор, звукова система, кейтеринг" });

            migrationBuilder.InsertData(
                table: "KeyCards",
                columns: new[] { "Id", "ActivationDate", "CardCode", "ExpiryDate", "GuestId", "RoomId", "Status" },
                values: new object[,]
                {
                    { 5, new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-301-2024-005", new DateTime(2024, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 5, "Неактивний" },
                    { 6, new DateTime(2024, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-204-2024-006", new DateTime(2024, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 8, "Неактивний" },
                    { 8, new DateTime(2024, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-203-2024-007", new DateTime(2024, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 7, "Неактивний" }
                });

            migrationBuilder.InsertData(
                table: "MaintenanceRequests",
                columns: new[] { "Id", "ClosedTime", "CreatedTime", "GuestId", "Priority", "ProblemDescription", "RoomId", "Status", "TechnicianId" },
                values: new object[,]
                {
                    { 6, new DateTime(2024, 11, 18, 20, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 18, 20, 0, 0, 0, DateTimeKind.Unspecified), 8, "Низький", "Заміна батарейок у пульті", 7, "Закрита", 6 },
                    { 7, null, new DateTime(2024, 11, 19, 22, 15, 0, 0, DateTimeKind.Unspecified), 7, "Високий", "Проблеми з освітленням у ванній", 8, "В роботі", 6 }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "BookingSource", "CheckInDate", "CheckOutDate", "GroupId", "GuestCount", "GuestId", "RoomId", "SpecialRequests", "Status", "TariffType" },
                values: new object[,]
                {
                    { 5, "Booking.com", new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 3, 7, "", "Скасовано", "Гнучкий" },
                    { 7, "Онлайн", new DateTime(2024, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 7, 8, "Високий поверх", "Підтверджене", "Гнучкий" },
                    { 8, "Телефон", new DateTime(2024, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 8, 7, "Ранній check-in", "Завершене", "Не гнучкий" }
                });

            migrationBuilder.InsertData(
                table: "WorkShifts",
                columns: new[] { "Id", "EmployeeId", "EndTime", "Floor", "ShiftDate", "ShiftType", "StartTime", "Status" },
                values: new object[] { 11, 6, new TimeSpan(0, 0, 0, 0, 0), null, new DateTime(2024, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Денна", new TimeSpan(0, 16, 0, 0, 0), "Запланована" });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "Currency", "GuestId", "OperationType", "PaymentMethod", "ReservationId", "TransactionStatus", "TransactionTime" },
                values: new object[,]
                {
                    { 5, 1700m, "USD", 3, "Повернення коштів", "Карта", 5, "Успішно", new DateTime(2024, 11, 8, 9, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 8500m, "UAH", 8, "Оплата проживання", "Карта", 8, "Успішно", new DateTime(2024, 10, 20, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 10200m, "UAH", 7, "Оплата проживання", "Карта", 7, "Відхилено", new DateTime(2024, 11, 22, 15, 30, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "ReservationServices",
                columns: new[] { "Id", "Quantity", "ReservationId", "ServiceDate", "ServiceId" },
                values: new object[,]
                {
                    { 11, 1, 8, new DateTime(2024, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 12, 2, 8, new DateTime(2024, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "BookingSource", "CheckInDate", "CheckOutDate", "GroupId", "GuestCount", "GuestId", "RoomId", "SpecialRequests", "Status", "TariffType" },
                values: new object[] { 6, "Телефон", new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2, 6, 5, "Пізній check-out, шампанське в номері", "Підтверджене", "Не гнучкий" });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "Currency", "GuestId", "OperationType", "PaymentMethod", "ReservationId", "TransactionStatus", "TransactionTime" },
                values: new object[] { 6, 56000m, "UAH", 6, "Оплата проживання", "Банківський переказ", 6, "Успішно", new DateTime(2024, 12, 1, 11, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "ReservationServices",
                columns: new[] { "Id", "Quantity", "ReservationId", "ServiceDate", "ServiceId" },
                values: new object[,]
                {
                    { 8, 1, 6, new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 9, 7, 6, new DateTime(2024, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 10, 2, 6, new DateTime(2024, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_GuestId",
                table: "Payments",
                column: "GuestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Guests_GuestId",
                table: "Payments",
                column: "GuestId",
                principalTable: "Guests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Guests_GuestId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_GuestId",
                table: "Payments");

            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ConferenceHalls",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "GuestId",
                table: "Payments");

            migrationBuilder.UpdateData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 2,
                column: "ScheduledTime",
                value: new DateTime(2024, 11, 16, 11, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 3,
                column: "ScheduledTime",
                value: new DateTime(2024, 11, 17, 9, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CompletedTime", "ScheduledTime" },
                values: new object[] { new DateTime(2024, 11, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 16, 14, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "ConferenceHalls",
                keyColumn: "Id",
                keyValue: 3,
                column: "Status",
                value: "Зайнятий");

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ActivationDate", "ExpiryDate", "GuestId", "Status" },
                values: new object[] { new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Активний" });

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "GuestId", "Status" },
                values: new object[] { null, "Неактивний" });

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 3,
                column: "GuestId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 4,
                column: "GuestId",
                value: null);

            migrationBuilder.UpdateData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTime(2024, 11, 14, 15, 30, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTime(2024, 11, 15, 9, 15, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amount", "TransactionTime" },
                values: new object[] { 8000m, new DateTime(2024, 11, 10, 14, 30, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amount", "Currency", "OperationType", "TransactionStatus" },
                values: new object[] { 7000m, "UAH", "Оплата проживання", "Очікування" });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 4,
                column: "Currency",
                value: "UAH");

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 1,
                column: "ServiceDate",
                value: new DateTime(2024, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 2,
                column: "ServiceDate",
                value: new DateTime(2024, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ReservationId", "ServiceDate", "ServiceId" },
                values: new object[] { 4, new DateTime(2024, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 });

            migrationBuilder.UpdateData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Quantity", "ServiceDate", "ServiceId" },
                values: new object[] { 1, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CheckInDate", "CheckOutDate", "Status" },
                values: new object[] { new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Активне" });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 2,
                column: "Status",
                value: "Підтверджене");

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4,
                column: "Status",
                value: "Вільний");

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EmployeeId", "Floor", "ShiftDate", "Status" },
                values: new object[] { 2, 1, new DateTime(2024, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Запланована" });

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EndTime", "ShiftDate", "ShiftType", "StartTime", "Status" },
                values: new object[] { new TimeSpan(0, 0, 0, 0, 0), new DateTime(2024, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Денна", new TimeSpan(0, 16, 0, 0, 0), "Запланована" });

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "EmployeeId", "EndTime", "ShiftDate", "ShiftType", "StartTime" },
                values: new object[] { 5, new TimeSpan(0, 16, 0, 0, 0), new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0) });

            migrationBuilder.UpdateData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "EmployeeId", "Floor", "ShiftDate", "Status" },
                values: new object[] { 5, null, new DateTime(2024, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Запланована" });
        }
    }
}
