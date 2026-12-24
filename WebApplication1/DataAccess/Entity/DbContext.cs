using Microsoft.EntityFrameworkCore;

namespace Transport.DataAccess.Entity
{
    public class TransportDbContext : DbContext
    {
        public TransportDbContext(DbContextOptions<TransportDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Driver> Drivers => Set<Driver>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Waylist> Waylists => Set<Waylist>();
        public DbSet<WorkLog> WorkLogs => Set<WorkLog>();
    }
}