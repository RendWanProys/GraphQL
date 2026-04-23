using System.ComponentModel.DataAnnotations;


namespace Transport.DataAccess.Entity
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required]
        public string Model { get; set; } = null!;

        [Required]
        public string Number { get; set; } = null!;

        public int Year { get; set; }

        public double Fuel100Km { get; set; }

        public ICollection<Waylist> Waylists { get; set; } = new List<Waylist>();
    }
}