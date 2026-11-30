namespace GraphQLClient.DataAccess.Model
{
    public class ClientSummaryStat
    {
        public int ClientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TripsCount { get; set; }
        public double TotalMileage { get; set; }
        public double TotalFuel { get; set; }
    }
}
