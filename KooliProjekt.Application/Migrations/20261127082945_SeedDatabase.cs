using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KooliProjekt.Application.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Car",
                columns: new[] { "Id", "Brand", "LicencePlate", "Reserved", "Type" },
                values: new object[,]
                {
                    { 1, "Toyota", "482 MKB", true, "Corolla" },
                    { 2, "Volkswagen", "719 TNH", true, "Golf" },
                    { 3, "Honda", "154 BVL", true, "Civic" },
                    { 4, "Ford", "893 KRP", true, "Focus" },
                    { 5, "BMW", "306 MJD", true, "320i" },
                    { 6, "Audi", "641 TSL", true, "A4" },
                    { 7, "Mercedes-Benz", "927 BNF", true, "C200" },
                    { 8, "Hyundai", "518 KGH", true, "Elantra" },
                    { 9, "Kia", "275 MLX", true, "Ceed" },
                    { 10, "Mazda", "830 TWR", true, "CX-5" },
                    { 11, "Nissan", "469 BPC", true, "Qashqai" },
                    { 12, "Skoda", "108 KZN", true, "Octavia" },
                    { 13, "Peugeot", "762 MYV", true, "308" },
                    { 14, "Renault", "394 TBD", true, "Megane" },
                    { 15, "Volvo", "653 BJL", true, "XC60" },
                    { 16, "Tesla", "912 KFR", true, "Model 3" },
                    { 17, "Subaru", "547 MHQ", true, "Forester" },
                    { 18, "Seat", "281 TPK", true, "Leon" },
                    { 19, "Opel", "804 BVC", true, "Astra" },
                    { 20, "Fiat", "437 KLM", true, "500" },
                    { 21, "Jeep", "690 MNR", true, "Compass" },
                    { 22, "Lexus", "126 TGS", true, "NX" },
                    { 23, "Dacia", "778 BDH", true, "Duster" },
                    { 24, "Suzuki", "351 KXJ", true, "Vitara" },
                    { 25, "Chevrolet", "615 MTZ", true, "Malibu" },
                    { 26, "Mitsubishi", "948 TYL", true, "Outlander" },
                    { 27, "Cupra", "502 BRW", true, "Formentor" },
                    { 28, "Polestar", "239 KVN", true, "2" },
                    { 29, "Alfa Romeo", "867 MXP", true, "Giulia" },
                    { 30, "Land Rover", "413 TZC", true, "Evoque" },
                    { 31, "Porsche", "746 BQM", true, "Macan" },
                    { 32, "Mini", "190 KHD", true, "Cooper" },
                    { 33, "Citroen", "584 MWF", true, "C4" },
                    { 34, "MG", "329 TVJ", true, "HS" },
                    { 35, "Genesis", "871 BKL", true, "G70" }
                });

            migrationBuilder.InsertData(
                table: "Client",
                columns: new[] { "Id", "Email", "IsCurentlyRenting", "LogedIn", "Name", "Password" },
                values: new object[,]
                {
                    { 1, "alice.johnson1@example.com", true, true, "Alice Johnson", "Password1!" },
                    { 2, "bob.smith2@example.com", true, true, "Bob Smith", "Password2!" },
                    { 3, "charlie.brown3@example.com", true, false, "Charlie Brown", "Password3!" },
                    { 4, "diana.prince4@example.com", true, true, "Diana Prince", "Password4!" },
                    { 5, "evan.wright5@example.com", true, false, "Evan Wright", "Password5!" },
                    { 6, "fiona.gallagher6@example.com", true, true, "Fiona Gallagher", "Password6!" },
                    { 7, "george.miller7@example.com", true, true, "George Miller", "Password7!" },
                    { 8, "hannah.abbott8@example.com", true, false, "Hannah Abbott", "Password8!" },
                    { 9, "ian.malcolm9@example.com", true, true, "Ian Malcolm", "Password9!" },
                    { 10, "julia.roberts10@example.com", true, false, "Julia Roberts", "Password10!" },
                    { 11, "kevin.hart11@example.com", true, true, "Kevin Hart", "Password11!" },
                    { 12, "laura.palmer12@example.com", true, true, "Laura Palmer", "Password12!" },
                    { 13, "mike.ross13@example.com", true, false, "Mike Ross", "Password13!" },
                    { 14, "nina.simone14@example.com", true, true, "Nina Simone", "Password14!" },
                    { 15, "oscar.wilde15@example.com", true, false, "Oscar Wilde", "Password15!" },
                    { 16, "paula.abdul16@example.com", true, true, "Paula Abdul", "Password16!" },
                    { 17, "quinn.fabray17@example.com", true, true, "Quinn Fabray", "Password17!" },
                    { 18, "rachel.green18@example.com", true, false, "Rachel Green", "Password18!" },
                    { 19, "sam.winchester19@example.com", true, true, "Sam Winchester", "Password19!" },
                    { 20, "tina.belcher20@example.com", true, false, "Tina Belcher", "Password20!" },
                    { 21, "uma.thurman21@example.com", true, true, "Uma Thurman", "Password21!" },
                    { 22, "victor.hugo22@example.com", true, true, "Victor Hugo", "Password22!" },
                    { 23, "wendy.darling23@example.com", true, false, "Wendy Darling", "Password23!" },
                    { 24, "xander.harris24@example.com", true, true, "Xander Harris", "Password24!" },
                    { 25, "yara.greyjoy25@example.com", true, false, "Yara Greyjoy", "Password25!" },
                    { 26, "zack.morris26@example.com", true, true, "Zack Morris", "Password26!" },
                    { 27, "amy.santiago27@example.com", true, true, "Amy Santiago", "Password27!" },
                    { 28, "ben.wyatt28@example.com", true, false, "Ben Wyatt", "Password28!" },
                    { 29, "chloe.decker29@example.com", true, true, "Chloe Decker", "Password29!" },
                    { 30, "dan.humphrey30@example.com", true, false, "Dan Humphrey", "Password30!" },
                    { 31, "elena.gilbert31@example.com", true, true, "Elena Gilbert", "Password31!" },
                    { 32, "fred.jones32@example.com", true, true, "Fred Jones", "Password32!" },
                    { 33, "gina.linetti33@example.com", true, false, "Gina Linetti", "Password33!" },
                    { 34, "harry.potter34@example.com", true, true, "Harry Potter", "Password34!" },
                    { 35, "iris.west35@example.com", true, false, "Iris West", "Password35!" }
                });

            migrationBuilder.InsertData(
                table: "Renting",
                columns: new[] { "Id", "CarId", "CarLicencePlate", "ClientId", "DistancePrice", "EndDate", "KmBegining", "KmEnd", "StartDate", "TimePrice" },
                values: new object[,]
                {
                    { 1, 1, "482 MKB", 1, 1, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 10000, 10250, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 40 },
                    { 2, 2, "719 TNH", 2, 1, new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 12000, 12400, new DateTime(2026, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 45 },
                    { 3, 3, "154 BVL", 3, 1, new DateTime(2026, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 8500, 8620, new DateTime(2026, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 38 },
                    { 4, 4, "893 KRP", 4, 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15000, 15500, new DateTime(2026, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 42 },
                    { 5, 5, "306 MJD", 5, 2, new DateTime(2026, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000, 5300, new DateTime(2026, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 70 },
                    { 6, 6, "641 TSL", 6, 2, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 9000, 9450, new DateTime(2026, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 68 },
                    { 7, 7, "927 BNF", 7, 2, new DateTime(2026, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 3200, 3410, new DateTime(2026, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 75 },
                    { 8, 8, "518 KGH", 8, 1, new DateTime(2026, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 18000, 18330, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 39 },
                    { 9, 9, "275 MLX", 9, 1, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 11200, 11520, new DateTime(2026, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 41 },
                    { 10, 10, "830 TWR", 10, 1, new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 14000, 14600, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 55 },
                    { 11, 11, "469 BPC", 11, 1, new DateTime(2026, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 16500, 16790, new DateTime(2026, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 52 },
                    { 12, 12, "108 KZN", 12, 1, new DateTime(2026, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 21000, 21500, new DateTime(2026, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 48 },
                    { 13, 13, "762 MYV", 13, 1, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 7400, 7610, new DateTime(2026, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 43 },
                    { 14, 14, "394 TBD", 14, 1, new DateTime(2026, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 13200, 13580, new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 44 },
                    { 15, 15, "653 BJL", 15, 2, new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 6100, 6650, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 72 },
                    { 16, 16, "912 KFR", 16, 2, new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2500, 2780, new DateTime(2026, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 80 },
                    { 17, 17, "547 MHQ", 17, 1, new DateTime(2026, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 19000, 19490, new DateTime(2026, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 58 },
                    { 18, 18, "281 TPK", 18, 1, new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 10500, 10720, new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 40 },
                    { 19, 19, "804 BVC", 19, 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 22000, 22310, new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 39 },
                    { 20, 20, "437 KLM", 20, 1, new DateTime(2026, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 4800, 5010, new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 35 },
                    { 21, 21, "690 MNR", 21, 1, new DateTime(2026, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 11000, 11520, new DateTime(2026, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 60 },
                    { 22, 22, "126 TGS", 22, 2, new DateTime(2026, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 3900, 4150, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 78 },
                    { 23, 23, "778 BDH", 23, 1, new DateTime(2026, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 17500, 17960, new DateTime(2026, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 37 },
                    { 24, 24, "351 KXJ", 24, 1, new DateTime(2026, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 9600, 9840, new DateTime(2026, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 42 },
                    { 25, 25, "615 MTZ", 25, 1, new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 14300, 14670, new DateTime(2026, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 46 },
                    { 26, 26, "948 TYL", 26, 1, new DateTime(2026, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 12800, 13320, new DateTime(2026, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 56 },
                    { 27, 27, "502 BRW", 27, 2, new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 4200, 4460, new DateTime(2026, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 64 },
                    { 28, 28, "239 KVN", 28, 2, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3100, 3580, new DateTime(2026, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 76 },
                    { 29, 29, "867 MXP", 29, 2, new DateTime(2026, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 5400, 5690, new DateTime(2026, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 69 },
                    { 30, 30, "413 TZC", 30, 2, new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2900, 3390, new DateTime(2026, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 82 },
                    { 31, 31, "746 BQM", 31, 2, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1800, 2050, new DateTime(2026, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 95 },
                    { 32, 32, "190 KHD", 32, 1, new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 7900, 8210, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 47 },
                    { 33, 33, "584 MWF", 33, 1, new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 15600, 15940, new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 41 },
                    { 34, 34, "329 TVJ", 34, 1, new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 6700, 7080, new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 50 },
                    { 35, 35, "871 BKL", 35, 2, new DateTime(2026, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2300, 2640, new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 73 }
                });

            migrationBuilder.InsertData(
                table: "Invoice",
                columns: new[] { "Id", "CarBrand", "CarLicencePlate", "CarType", "ClientName", "RentingId" },
                values: new object[,]
                {
                    { 1, "Toyota", "482 MKB", "Corolla", "Alice Johnson", 1 },
                    { 2, "Volkswagen", "719 TNH", "Golf", "Bob Smith", 2 },
                    { 3, "Honda", "154 BVL", "Civic", "Charlie Brown", 3 },
                    { 4, "Ford", "893 KRP", "Focus", "Diana Prince", 4 },
                    { 5, "BMW", "306 MJD", "320i", "Evan Wright", 5 },
                    { 6, "Audi", "641 TSL", "A4", "Fiona Gallagher", 6 },
                    { 7, "Mercedes-Benz", "927 BNF", "C200", "George Miller", 7 },
                    { 8, "Hyundai", "518 KGH", "Elantra", "Hannah Abbott", 8 },
                    { 9, "Kia", "275 MLX", "Ceed", "Ian Malcolm", 9 },
                    { 10, "Mazda", "830 TWR", "CX-5", "Julia Roberts", 10 },
                    { 11, "Nissan", "469 BPC", "Qashqai", "Kevin Hart", 11 },
                    { 12, "Skoda", "108 KZN", "Octavia", "Laura Palmer", 12 },
                    { 13, "Peugeot", "762 MYV", "308", "Mike Ross", 13 },
                    { 14, "Renault", "394 TBD", "Megane", "Nina Simone", 14 },
                    { 15, "Volvo", "653 BJL", "XC60", "Oscar Wilde", 15 },
                    { 16, "Tesla", "912 KFR", "Model 3", "Paula Abdul", 16 },
                    { 17, "Subaru", "547 MHQ", "Forester", "Quinn Fabray", 17 },
                    { 18, "Seat", "281 TPK", "Leon", "Rachel Green", 18 },
                    { 19, "Opel", "804 BVC", "Astra", "Sam Winchester", 19 },
                    { 20, "Fiat", "437 KLM", "500", "Tina Belcher", 20 },
                    { 21, "Jeep", "690 MNR", "Compass", "Uma Thurman", 21 },
                    { 22, "Lexus", "126 TGS", "NX", "Victor Hugo", 22 },
                    { 23, "Dacia", "778 BDH", "Duster", "Wendy Darling", 23 },
                    { 24, "Suzuki", "351 KXJ", "Vitara", "Xander Harris", 24 },
                    { 25, "Chevrolet", "615 MTZ", "Malibu", "Yara Greyjoy", 25 },
                    { 26, "Mitsubishi", "948 TYL", "Outlander", "Zack Morris", 26 },
                    { 27, "Cupra", "502 BRW", "Formentor", "Amy Santiago", 27 },
                    { 28, "Polestar", "239 KVN", "2", "Ben Wyatt", 28 },
                    { 29, "Alfa Romeo", "867 MXP", "Giulia", "Chloe Decker", 29 },
                    { 30, "Land Rover", "413 TZC", "Evoque", "Dan Humphrey", 30 },
                    { 31, "Porsche", "746 BQM", "Macan", "Elena Gilbert", 31 },
                    { 32, "Mini", "190 KHD", "Cooper", "Fred Jones", 32 },
                    { 33, "Citroen", "584 MWF", "C4", "Gina Linetti", 33 },
                    { 34, "MG", "329 TVJ", "HS", "Harry Potter", 34 },
                    { 35, "Genesis", "871 BKL", "G70", "Iris West", 35 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Invoice",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Renting",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Car",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Client",
                keyColumn: "Id",
                keyValue: 35);
        }
    }
}
