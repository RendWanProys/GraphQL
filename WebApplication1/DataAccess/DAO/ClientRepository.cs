using Microsoft.EntityFrameworkCore;
using Transport.DataAccess.Entity;

namespace Transport.DataAccess.DAO
{
    public class ClientRepository
    {
        private readonly TransportDbContext _context;

        public ClientRepository(TransportDbContext context) => _context = context;

        public List<Client> GetAll() => _context.Clients.ToList();

        public List<Client> GetAllWithWaylists() => _context.Clients
            .Include(c => c.Waylists)
            .ToList();

        public Client? GetById(int id) => _context.Clients
            .Include(c => c.Waylists)
            .FirstOrDefault(c => c.ClientId == id);

        public async Task<Client> Create(Client client)
        {
            await _context.Clients.AddAsync(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<Client?> Edit(Client client)
        {
            var existing = await _context.Clients.FindAsync(client.ClientId);
            if (existing == null) return null;

            existing.Name = client.Name;
            existing.Phone = client.Phone;
            existing.Email = client.Email;
            

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Client?> Delete(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return null;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public List<ClientSummaryStat> GetClientSummaryStats() => _context.Clients
            .Select(c => new ClientSummaryStat
            {
                ClientId = c.ClientId,
                Name = c.Name,
                TripsCount = c.Waylists.Count,
                TotalMileage = c.Waylists.Sum(w => w.EndMileage - w.StartMileage),
                TotalFuel = c.Waylists.Sum(w => w.FuelUsed)
            })
            .ToList()
            .OrderByDescending(s => s.TotalMileage)
            .ToList();
    }
}