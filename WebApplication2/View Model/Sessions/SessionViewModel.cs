namespace WebApplication2.View_Model.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TimeSpan Duration => EndDate - StartDate;
        public int Capacity { get; set; }
        public string Status { get; set; } = default!;
        public string TimeRangeDisplay { get; set; } = default!;
    }
}
