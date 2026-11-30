namespace GraphQLClient.DataAccess.Model
{
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime HireDate { get; set; } = DateTime.Today;
        public int Experience { get; set; }
        public List<Waylist> Waylists { get; set; } = new();
        public List<WorkLog> WorkLogs { get; set; } = new();
    }
}
