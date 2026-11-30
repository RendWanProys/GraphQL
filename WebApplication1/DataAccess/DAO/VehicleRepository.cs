using Microsoft.EntityFrameworkCore;
using Transport.DataAccess.Entity;

namespace Transport.DataAccess.DAO
{
    public class VehicleRepository
    {
        private readonly TransportDbContext _context;

        public VehicleRepository(TransportDbContext context) => _context = context;

        public List<Vehicle> GetAll() => _context.Vehicles.ToList();

        public Vehicle? GetById(int id) => _context.Vehicles
            .FirstOrDefault(v => v.VehicleId == id);

        public async Task<Vehicle> Create(Vehicle vehicle)
        {
            await _context.Vehicles.AddAsync(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }

        public async Task<Vehicle?> Edit(Vehicle vehicle)
        {
            var existing = await _context.Vehicles.FindAsync(vehicle.VehicleId);
            if (existing == null) return null;

            existing.Model = vehicle.Model;
            existing.Number = vehicle.Number;
            existing.Year = vehicle.Year;
            existing.Fuel100Km = vehicle.Fuel100Km;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Vehicle?> Delete(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null) return null;

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();
            return vehicle;
        }
        
        public Vehicle? GetCertificate(int id) => _context.Vehicles
            .Include(v => v.Waylists)
                .ThenInclude(w => w.Driver)
            .Include(v => v.Waylists)
                .ThenInclude(w => w.Client)
            .FirstOrDefault(v => v.VehicleId == id);

        public async Task<double> GetFuelConsumption(int vehicleId, DateTime from, DateTime to)
        {
            var vehicle = await _context.Vehicles.FindAsync(vehicleId);
            if (vehicle == null) return 0;

            var totalMileage = await GetTotalMileage(vehicleId, from, to);

            return (totalMileage * vehicle.Fuel100Km) / 100;
        }
        
        public async Task<double> GetTotalMileage(int vehicleId, DateTime from, DateTime to)
        {
            var fromDate = from.TimeOfDay == TimeSpan.Zero ? from.Date : from;
            var toExclusive = to.TimeOfDay == TimeSpan.Zero ? to.Date.AddDays(1) : to;

            var query = _context.Waylists.Where(w => w.VehicleId == vehicleId && w.Date >= fromDate);
            query = to.TimeOfDay == TimeSpan.Zero
                ? query.Where(w => w.Date < toExclusive)
                : query.Where(w => w.Date <= toExclusive);

            return await query.SumAsync(w => w.EndMileage - w.StartMileage);
        }

        public List<Vehicle> GetAllWithUsageDates() => _context.Vehicles
            .Include(v => v.Waylists)
            .ToList();

        public List<Vehicle> GetVehiclesFromYear(int minYear) => _context.Vehicles
            .Where(v => v.Year >= minYear)
            .OrderByDescending(v => v.Year)
            .ToList();
    }
};
        