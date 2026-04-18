
namespace SportsGym.Models
{
    public class GroupTraining
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public DateTime DateTime { get; set; }
        public int DurationMinutes { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        public int GymHallId { get; set; }
        public GymHall GymHall { get; set; }
        public int MaxParticipants { get; set; }
        public ICollection<GroupTrainingRegistration> Registrations { get; set; }
    }
}