namespace Shared
{
    public class Schedules
    {
        public int ScheduleID { get; set; }
        public int EmployeeID { get; set; }
        public string TaskDescription { get; set; }
        public DateTime Date { get; set; } // Date spécifique
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; } // Nullable pour les mises à jour
    }
}
