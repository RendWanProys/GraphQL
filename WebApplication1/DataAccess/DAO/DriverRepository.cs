using Microsoft.EntityFrameworkCore;
using Transport.DataAccess.Entity;

namespace Transport.DataAccess.DAO
{
    public class DriverRepository
    {
        private readonly TransportDbContext _context;

        public DriverRepository(TransportDbContext context) => _context = context;

        public List<Driver> GetAll() => _context.Drivers.ToList();

        public List<Driver> GetAllWithDetails() => _context.Drivers
            .Include(d => d.Waylists)
            .Include(d => d.WorkLogs)
            .ToList();

        public Driver? GetById(int id) => _context.Drivers
            .Include(d => d.Waylists)
            .Include(d => d.WorkLogs)
            .FirstOrDefault(d => d.DriverId == id);

        public async Task<Driver> Create(Driver driver)
        {
            await _context.Drivers.AddAsync(driver);
            await _context.SaveChangesAsync();
            return driver;
        }

        public async Task<Driver?> Edit(Driver driver)
        {
            var existing = await _context.Drivers.FindAsync(driver.DriverId);
            if (existing == null) return null;

            existing.FullName = driver.FullName;
            existing.LicenseNumber = driver.LicenseNumber;
            existing.HireDate = driver.HireDate;
            existing.Experience = driver.Experience;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Driver?> Delete(int id)
        {
            var driver = await _context.Drivers.FindAsync(id);
            if (driver == null) return null;

            _context.Drivers.Remove(driver);
            await _context.SaveChangesAsync();
            return driver;
        }
        public Driver? GetDriverCard(int driverId) => _context.Drivers
            .Include(d => d.Waylists)
                .ThenInclude(w => w.Vehicle)
            .Include(d => d.Waylists)
                .ThenInclude(w => w.Client)
            .Include(d => d.WorkLogs)
            .FirstOrDefault(d => d.DriverId == driverId);

        public List<Driver> GetExperiencedDrivers(int minExperience) => _context.Drivers
            .Where(d => d.Experience >= minExperience)
            .OrderByDescending(d => d.Experience)
            .ToList();

        public List<DriverMileageStat> GetTopDriversByMileage() => _context.Drivers
            .Select(d => new DriverMileageStat
            {
                DriverId = d.DriverId,
                FullName = d.FullName,
                TripsCount = d.Waylists.Count,
                TotalMileage = d.Waylists.Sum(w => w.EndMileage - w.StartMileage),
                TotalFuel = d.Waylists.Sum(w => w.FuelUsed)
            })
            .ToList()
            .OrderByDescending(s => s.TotalMileage)
            .ToList();
    }
}