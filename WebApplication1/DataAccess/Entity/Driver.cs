using System.ComponentModel.DataAnnotations;

namespace Transport.DataAccess.Entity
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }

        [Required]
        public string FullName { get; set; } = null!;

        public string LicenseNumber { get; set; } = null!;

        public DateTime HireDate { get; set; }

        public int Experience { get; set; }

        public ICollection<Waylist> Waylists { get; set; } = new List<Waylist>();
        public ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
    }
}