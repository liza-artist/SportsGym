
namespace SportsGym.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string Status { get; set; } // "Тренер", "Главный тренер", "Старший тренер"
        public string Specialization { get; set; } // "Индивидуальные тренировки", "Танцы", "Йога"
        public string WorkSchedule { get; set; } // например, "Пн-Пт 9:00-18:00"
        public ICollection<GroupTraining> GroupTrainings { get; set; }
        public ICollection<IndividualTraining> IndividualTrainings { get; set; }
    }
}