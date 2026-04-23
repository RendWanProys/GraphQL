using System.ComponentModel.DataAnnotations;

namespace Transport.DataAccess.Entity
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public ICollection<Waylist> Waylists { get; set; } = new List<Waylist>();
    }
}