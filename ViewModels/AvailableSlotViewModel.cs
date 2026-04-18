namespace SportsGym.ViewModels
{
    public class AvailableSlotViewModel
    {
        public int TrainerId { get; set; }
        public string TrainerName { get; set; }
        public string Specialization { get; set; }
        public DateTime DateTime { get; set; }
        public int DurationMinutes { get; set; }
    }
}