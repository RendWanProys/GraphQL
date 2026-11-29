namespace GraphQLClient.DataAccess.Model
{
    public class WorkLog
    {
        public int WorkLogId { get; set; }
        public int DriverId { get; set; }
        public Driver? Driver { get; set; }
        public DateTime WorkDate { get; set; } = DateTime.Today;
        public double HoursWorked { get; set; }
    }
}
