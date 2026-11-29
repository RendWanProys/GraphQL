namespace GraphQLClient.DataAccess.Model
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public int Year { get; set; } = DateTime.Today.Year;
        public double Fuel100Km { get; set; }
        public List<Waylist> Waylists { get; set; } = new();
    }
}
