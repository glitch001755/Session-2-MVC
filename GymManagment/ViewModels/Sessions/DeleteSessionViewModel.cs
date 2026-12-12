namespace GymManagment.ViewModels.Sessions
{
    public class DeleteSessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TimeRangeDisplay =>
            $"{StartDate.ToString("hh:mm tt")} - {EndDate.ToString("hh:mm tt")}";
    }
}