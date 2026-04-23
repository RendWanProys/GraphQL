using System.ComponentModel.DataAnnotations;

namespace Transport.DataAccess.Entity
{
    public class Waylist
    {
        [Key]
        public int WaylistId { get; set; }

        public DateTime Date { get; set; }

        public int DriverId { get; set; }
        public Driver Driver { get; set; } = null!;

        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public double StartMileage { get; set; }
        public double EndMileage { get; set; }

        // можно хранить, можно считать — оставим для истории
        public double FuelUsed { get; set; }
    }
}