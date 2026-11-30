namespace GraphQLClient.DataAccess.Model
{
    public class Waylist
    {
        public int WaylistId { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public int DriverId { get; set; }
        public Driver? Driver { get; set; }
        public int VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public double StartMileage { get; set; }
        public double EndMileage { get; set; }
        public double FuelUsed { get; set; }
    }
}
