using Microsoft.EntityFrameworkCore;
using Transport.DataAccess.Entity;

namespace Transport.DataAccess.DAO
{
    public class WorkLogRepository
    {
        private readonly TransportDbContext _context;

        public WorkLogRepository(TransportDbContext context) => _context = context;

        public List<WorkLog> GetAll() => _context.WorkLogs.ToList();

        public WorkLog GetById(int id) => _context.WorkLogs
            .Include(w => w.Driver)
            .FirstOrDefault(w => w.WorkLogId == id)!;

        public async Task<WorkLog> Create(WorkLog workLog)
        {
            await _context.WorkLogs.AddAsync(workLog);
            await _context.SaveChangesAsync();
            return workLog;
        }

        public async Task<WorkLog> Edit(WorkLog workLog)
        {
            var existing = await _context.WorkLogs.FindAsync(workLog.WorkLogId);
            if (existing == null) return null!;

            existing.DriverId = workLog.DriverId;
            existing.WorkDate = workLog.WorkDate;
            existing.HoursWorked = workLog.HoursWorked;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<WorkLog> Delete(int id)
        {
            var workLog = await _context.WorkLogs.FindAsync(id);
            if (workLog == null) return null!;

            _context.WorkLogs.Remove(workLog);
            await _context.SaveChangesAsync();
            return workLog;
        }

        public List<WorkLog> GetDriverTimesheet(int driverId, DateTime from, DateTime to) => _context.WorkLogs
        .Where(w => w.DriverId == driverId && w.WorkDate >= from && w.WorkDate <= to)
        .OrderBy(w => w.WorkDate)
        .ToList();
    }
}