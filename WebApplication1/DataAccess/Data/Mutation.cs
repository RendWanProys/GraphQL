using Transport.DataAccess.DAO;
using Transport.DataAccess.Entity;
using HotChocolate.Subscriptions;

namespace Transport.DataAccess.Data
{
    public class Mutation
    {
        public async Task<Driver> CreateDriver(
            [Service] DriverRepository repo, 
            [Service] ITopicEventSender sender,
            string fullName, string licenseNumber, DateTime hireDate, int experience)
        {
            var driver = new Driver { FullName = fullName, LicenseNumber = licenseNumber, HireDate = hireDate, Experience = experience };
            var created = await repo.Create(driver);
            await sender.SendAsync("DriverCreated", created);
            return created;
        }

        public async Task<Driver?> EditDriver(
            [Service] DriverRepository repo, 
            [Service] ITopicEventSender sender,
            int driverId, string fullName, string licenseNumber, DateTime hireDate, int experience)
        {
            var driver = new Driver { DriverId = driverId, FullName = fullName, LicenseNumber = licenseNumber, HireDate = hireDate, Experience = experience };
            var updated = await repo.Edit(driver);
            if (updated != null)
            {
                await sender.SendAsync("DriverCreated", updated);
            }
            return updated;
        }

        public async Task<Driver?> DeleteDriver(
            [Service] DriverRepository repo, 
            [Service] ITopicEventSender sender, int id)
        {
            return await repo.Delete(id);
        }

        public async Task<Vehicle> CreateVehicle(
            [Service] VehicleRepository repo, 
            [Service] ITopicEventSender sender,
            string model, string number, int year, double fuel100Km)
        {
            var vehicle = new Vehicle { Model = model, Number = number, Year = year, Fuel100Km = fuel100Km };
            var created = await repo.Create(vehicle);
            await sender.SendAsync("VehicleCreated", created);
            return created;
        }

        public async Task<Vehicle?> EditVehicle(
            [Service] VehicleRepository repo, 
            [Service] ITopicEventSender sender,
            int vehicleId, string model, string number, int year, double fuel100Km)
        {
            var vehicle = new Vehicle { VehicleId = vehicleId, Model = model, Number = number, Year = year, Fuel100Km = fuel100Km };
            return await repo.Edit(vehicle);
        }

        public async Task<Vehicle?> DeleteVehicle(
            [Service] VehicleRepository repo, int id)
        {
            return await repo.Delete(id);
        }

        public async Task<Client> CreateClient(
            [Service] ClientRepository repo, 
            [Service] ITopicEventSender sender,
            string name, string? phone, string? email)
        {
            var client = new Client { Name = name, Phone = phone, Email = email };
            var created = await repo.Create(client);
            await sender.SendAsync("ClientCreated", created);
            return created;
        }

        public async Task<Client?> EditClient(
            [Service] ClientRepository repo, 
            [Service] ITopicEventSender sender,
            int clientId, string name, string? phone, string? email)
        {
            var client = new Client { ClientId = clientId, Name = name, Phone = phone, Email = email };
            return await repo.Edit(client);
        }

        public async Task<Client?> DeleteClient(
            [Service] ClientRepository repo, int id)
        {
            return await repo.Delete(id);
        }

        public async Task<Waylist> CreateWaylist(
            [Service] WaylistRepository repo, 
            [Service] ITopicEventSender sender,
            DateTime date, int driverId, int vehicleId, int clientId, double startMileage, double endMileage, double fuelUsed)
        {
            var waylist = new Waylist
            {
                Date = date,
                DriverId = driverId,
                VehicleId = vehicleId,
                ClientId = clientId,
                StartMileage = startMileage,
                EndMileage = endMileage,
                FuelUsed = fuelUsed
            };
            var created = await repo.Create(waylist);
            await sender.SendAsync("WaylistCreated", created);
            return created;
        }

        public async Task<Waylist?> EditWaylist(
            [Service] WaylistRepository repo, 
            [Service] ITopicEventSender sender,
            int waylistId, DateTime date, int driverId, int vehicleId, int clientId, double startMileage, double endMileage, double fuelUsed)
        {
            var waylist = new Waylist
            {
                WaylistId = waylistId,
                Date = date,
                DriverId = driverId,
                VehicleId = vehicleId,
                ClientId = clientId,
                StartMileage = startMileage,
                EndMileage = endMileage,
                FuelUsed = fuelUsed
            };
            return await repo.Edit(waylist);
        }

        public async Task<Waylist?> DeleteWaylist(
            [Service] WaylistRepository repo, int id)
        {
            return await repo.Delete(id);
        }

        public async Task<WorkLog> CreateWorkLog(
            [Service] WorkLogRepository repo, 
            [Service] ITopicEventSender sender,
            int driverId, DateTime workDate, double hoursWorked)
        {
            var log = new WorkLog { DriverId = driverId, WorkDate = workDate, HoursWorked = hoursWorked };
            return await repo.Create(log);
        }

        public async Task<WorkLog?> EditWorkLog(
            [Service] WorkLogRepository repo, 
            [Service] ITopicEventSender sender,
            int workLogId, int driverId, DateTime workDate, double hoursWorked)
        {
            var log = new WorkLog { WorkLogId = workLogId, DriverId = driverId, WorkDate = workDate, HoursWorked = hoursWorked };
            return await repo.Edit(log);
        }

        public async Task<WorkLog?> DeleteWorkLog(
            [Service] WorkLogRepository repo, int id)
        {
            return await repo.Delete(id);
        }
        public async Task<Waylist> CreateWaylistDraft(
        [Service] WaylistRepository repo,
        [Service] ITopicEventSender eventSender,
        int driverId, int vehicleId, int clientId,
        DateTime date, double startMileage)
        {
            var waylist = new Waylist
            {
                DriverId = driverId,
                VehicleId = vehicleId,
                ClientId = clientId,
                Date = date,
                StartMileage = startMileage,
                EndMileage = startMileage,
                FuelUsed = 0
            };
            var result = await repo.Create(waylist);
            await eventSender.SendAsync("WaylistCreated", result);
            return result;
        }
    }
}
