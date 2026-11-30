using Microsoft.EntityFrameworkCore;
using Transport.DataAccess.Entity;

namespace Transport.DataAccess.DAO
{
    public class WaylistRepository
    {
        private readonly TransportDbContext _context;

        public WaylistRepository(TransportDbContext context) => _context = context;

        public List<Waylist> GetAll() => _context.Waylists
            .Include(w => w.Driver)
            .Include(w => w.Vehicle)
            .Include(w => w.Client)
            .OrderByDescending(w => w.Date)
            .ToList();

        public Waylist? GetById(int id) => _context.Waylists
            .Include(w => w.Driver)
            .Include(w => w.Vehicle)
            .Include(w => w.Client)
            .FirstOrDefault(w => w.WaylistId == id);

        public async Task<Waylist> Create(Waylist waylist)
        {
            await _context.Waylists.AddAsync(waylist);
            await _context.SaveChangesAsync();
            return GetById(waylist.WaylistId)!;
        }

        public async Task<Waylist?> Edit(Waylist waylist)
        {
            var existing = await _context.Waylists.FindAsync(waylist.WaylistId);
            if (existing == null) return null;

            existing.Date = waylist.Date;
            existing.DriverId = waylist.DriverId;
            existing.VehicleId = waylist.VehicleId;
            existing.ClientId = waylist.ClientId;
            existing.StartMileage = waylist.StartMileage;
            existing.EndMileage = waylist.EndMileage;
            existing.FuelUsed = waylist.FuelUsed;

            await _context.SaveChangesAsync();
            return GetById(existing.WaylistId);
        }

        public async Task<Waylist?> Delete(int id)
        {
            var waylist = GetById(id);
            if (waylist == null) return null;

            _context.Waylists.Remove(waylist);
            await _context.SaveChangesAsync();
            return waylist;
        }

        public List<Waylist> GetByDate(DateTime date)
        {
            var dayStart = date.Date;
            var dayEnd = dayStart.AddDays(1);
            return _context.Waylists
                .Include(w => w.Driver)
                .Include(w => w.Vehicle)
                .Include(w => w.Client)
                .Where(w => w.Date >= dayStart && w.Date < dayEnd)
                .ToList();
        }

        public async Task<FuelMileageStats> GetTotalStats(DateTime from, DateTime to)
        {
            var fromDate = from.TimeOfDay == TimeSpan.Zero ? from.Date : from;
            var query = _context.Waylists.Where(w => w.Date >= fromDate);
            query = to.TimeOfDay == TimeSpan.Zero
                ? query.Where(w => w.Date < to.Date.AddDays(1))
                : query.Where(w => w.Date <= to);

            var waylists = await query.ToListAsync();

            return new FuelMileageStats
            {
                TotalFuel = waylists.Any() ? waylists.Sum(w => w.FuelUsed) : 0,
                TotalMileage = waylists.Any() ? waylists.Sum(w => w.EndMileage - w.StartMileage) : 0
            };
        }

        public List<Waylist> GetByClient(int clientId) => _context.Waylists
            .Include(w => w.Driver)
            .Include(w => w.Vehicle)
            .Include(w => w.Client)
            .Where(w => w.ClientId == clientId)
            .OrderByDescending(w => w.Date)
            .ToList();
    }
}