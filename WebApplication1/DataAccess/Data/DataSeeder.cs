using Faker;
using Transport.DataAccess.Entity;
using System;
using System.Collections.Generic;

namespace Transport.DataAccess.Data
{
    public static class DataSeeder
    {
        public static void SeedData(TransportDbContext db)
        {
            if (!db.Clients.Any())
            {
                var rnd = new Random();
                // Безопасная генерация случайной даты в прошлом
                DateTime RandomPastDate() => DateTime.Now.AddDays(-rnd.Next(30, 365));

                // 1. Клиенты
                var clients = new List<Client>();
                for (int i = 0; i < 5; i++)
                {
                    clients.Add(new Client
                    {
                        Name = Faker.Name.FullName(),
                        Phone = "+7" + rnd.Next(900000000, 999999999),
                        Email = Faker.Internet.Email()
                    });
                }
                db.Clients.AddRange(clients);

                // 2. Водители
                var drivers = new List<Driver>();
                for (int i = 0; i < 5; i++)
                {
                    drivers.Add(new Driver
                    {
                        FullName = Faker.Name.FullName(),
                        LicenseNumber = $"AB-{rnd.Next(1000, 9999)}",
                        HireDate = RandomPastDate(),
                        Experience = rnd.Next(1, 25)
                    });
                }
                db.Drivers.AddRange(drivers);

                // 3. Автомобили
                string[] models = { "KAMAZ-5490", "MAN TGX", "Volvo FH", "DAF XF", "Scania R" };
                var vehicles = new List<Vehicle>();
                for (int i = 0; i < 5; i++)
                {
                    vehicles.Add(new Vehicle
                    {
                        Model = models[i],
                        Number = $"Е{rnd.Next(100, 999)}КХ{rnd.Next(10, 99)}",
                        Year = rnd.Next(2015, 2026),
                        Fuel100Km = Math.Round(rnd.NextDouble() * 10 + 8, 2)
                    });
                }
                db.Vehicles.AddRange(vehicles);
                db.SaveChanges(); // Фиксируем ID для связей

                // 4. Путевые листы
                var waylists = new List<Waylist>();
                for (int i = 0; i < 10; i++)
                {
                    var startMileage = rnd.Next(10000, 50000);
                    var distance = rnd.Next(50, 400);
                    var fuelUsed = Math.Round(distance * vehicles[i % 5].Fuel100Km / 100, 2);

                    waylists.Add(new Waylist
                    {
                        Date = RandomPastDate(),
                        DriverId = drivers[i % 5].DriverId,
                        VehicleId = vehicles[i % 5].VehicleId,
                        ClientId = clients[i % 5].ClientId,
                        StartMileage = startMileage,
                        EndMileage = startMileage + distance,
                        FuelUsed = fuelUsed
                    });
                }
                db.Waylists.AddRange(waylists);

                // 5. WorkLog
                var workLogs = new List<WorkLog>();
                for (int i = 0; i < 10; i++)
                {
                    workLogs.Add(new WorkLog
                    {
                        DriverId = drivers[i % 5].DriverId,
                        WorkDate = RandomPastDate(),
                        HoursWorked = Math.Round(rnd.NextDouble() * 9 + 1, 1)
                    });
                }
                db.WorkLogs.AddRange(workLogs);
                db.SaveChanges();
            }
        }
    }
}