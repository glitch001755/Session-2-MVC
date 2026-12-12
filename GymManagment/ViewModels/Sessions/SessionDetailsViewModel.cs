namespace GymManagment.ViewModels.Sessions
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; } = default!;
        public string TimeRangeDisplay =>
            $"{StartDate.ToString("hh:mm tt")} - {EndDate.ToString("hh:mm tt")}";

        public TimeSpan Duration => EndDate - StartDate;
    }
}