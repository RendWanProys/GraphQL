using Microsoft.EntityFrameworkCore;
using Transport.DataAccess.Entity;

namespace Transport.DataAccess.DAO
{
    public class WorkLogRepository
    {
        private readonly TransportDbContext _context;

        public WorkLogRepository(TransportDbContext context) => _context = context;

        public List<WorkLog> GetAll() => _context.WorkLogs
            .Include(w => w.Driver)
            .ToList();

        public WorkLog? GetById(int id) => _context.WorkLogs
            .Include(w => w.Driver)
            .FirstOrDefault(w => w.WorkLogId == id);

        public async Task<WorkLog> Create(WorkLog workLog)
        {
            await _context.WorkLogs.AddAsync(workLog);
            await _context.SaveChangesAsync();
            return GetById(workLog.WorkLogId)!;
        }

        public async Task<WorkLog?> Edit(WorkLog workLog)
        {
            var existing = await _context.WorkLogs.FindAsync(workLog.WorkLogId);
            if (existing == null) return null;

            existing.DriverId = workLog.DriverId;
            existing.WorkDate = workLog.WorkDate;
            existing.HoursWorked = workLog.HoursWorked;

            await _context.SaveChangesAsync();
            return GetById(existing.WorkLogId);
        }

        public async Task<WorkLog?> Delete(int id)
        {
            var workLog = GetById(id);
            if (workLog == null) return null;

            _context.WorkLogs.Remove(workLog);
            await _context.SaveChangesAsync();
            return workLog;
        }

        public List<WorkLog> GetDriverTimesheet(int driverId, DateTime from, DateTime to)
        {
            var fromDate = from.TimeOfDay == TimeSpan.Zero ? from.Date : from;
            var query = _context.WorkLogs
                .Include(w => w.Driver)
                .Where(w => w.DriverId == driverId && w.WorkDate >= fromDate);

            query = to.TimeOfDay == TimeSpan.Zero
                ? query.Where(w => w.WorkDate < to.Date.AddDays(1))
                : query.Where(w => w.WorkDate <= to);

            return query.OrderBy(w => w.WorkDate).ToList();
        }
    }
}