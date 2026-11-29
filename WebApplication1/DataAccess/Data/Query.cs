using Transport.DataAccess.DAO;
using Transport.DataAccess.Entity;
using HotChocolate;

namespace GraphQLAPI.DataAccess.Data
{
    public class Query
    {
        public List<Waylist> GetAllWaylists([Service] WaylistRepository repo) => repo.GetAll();
        
        public Driver? GetDriverCard([Service] DriverRepository repo, int driverId) => repo.GetDriverCard(driverId);
        
        public Vehicle? GetVehicleCertificate([Service] VehicleRepository repo, int id) => repo.GetCertificate(id);
        
        public async Task<double> GetFuelConsumption(
        [Service] VehicleRepository repo,
        int vehicleId,
        DateTime from,
        DateTime to) => await repo.GetFuelConsumption(vehicleId, from, to);

        public async Task<double> GetTotalMileage(
        [Service] VehicleRepository repo,
        int vehicleId, DateTime from, DateTime to) =>
        await repo.GetTotalMileage(vehicleId, from, to);

        public List<Driver> GetAllDrivers([Service] DriverRepository repo) => repo.GetAll();

        public List<Vehicle> GetAllVehiclesWithDates([Service] VehicleRepository repo) => repo.GetAllWithUsageDates();

        public List<Client> GetAllClients([Service] ClientRepository repo) => repo.GetAll();

        public List<WorkLog> GetAllWorkLogs([Service] WorkLogRepository repo) => repo.GetAll();

        public List<WorkLog> GetDriverTimesheet([Service] WorkLogRepository repo, int driverId, DateTime from, DateTime to) => repo.GetDriverTimesheet(driverId, from, to);

        public List<Waylist> GetWaylistsByDate([Service] WaylistRepository repo, DateTime date) => repo.GetByDate(date);

        public async Task<FuelMileageStats> GetTotalStats(
        [Service] WaylistRepository repo,
        DateTime from,
        DateTime to) => await repo.GetTotalStats(from, to);

        public List<Driver> GetExperiencedDrivers([Service] DriverRepository repo, int minExperience) =>
            repo.GetExperiencedDrivers(minExperience);

        public List<Vehicle> GetVehiclesFromYear([Service] VehicleRepository repo, int minYear) =>
            repo.GetVehiclesFromYear(minYear);

        public List<Waylist> GetWaylistsByClient([Service] WaylistRepository repo, int clientId) =>
            repo.GetByClient(clientId);

        public List<DriverMileageStat> GetTopDriversByMileage([Service] DriverRepository repo) =>
            repo.GetTopDriversByMileage();

        public List<ClientSummaryStat> GetClientSummaryStats([Service] ClientRepository repo) =>
            repo.GetClientSummaryStats();

    }
}
