
namespace SportsGym.Models
{
    public class IndividualTraining
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public int DurationMinutes { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public bool IsConfirmed { get; set; } // подтверждена администрацией/тренером
    }
}