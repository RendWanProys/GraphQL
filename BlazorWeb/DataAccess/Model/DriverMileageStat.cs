namespace GraphQLClient.DataAccess.Model
{
    public class DriverMileageStat
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int TripsCount { get; set; }
        public double TotalMileage { get; set; }
        public double TotalFuel { get; set; }
    }
}
