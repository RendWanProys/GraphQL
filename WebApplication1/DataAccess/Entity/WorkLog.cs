using System.ComponentModel.DataAnnotations;

namespace Transport.DataAccess.Entity
{
    public class WorkLog
    {
        [Key]
        public int WorkLogId { get; set; }

        public int DriverId { get; set; }
        public Driver Driver { get; set; } = null!;

        public DateTime WorkDate { get; set; }

        public double HoursWorked { get; set; }
    }
}