using SportsGym.Models;

namespace SportsGym.ViewModels
{
    public class TrainerScheduleViewModel
    {
        public string TrainerName { get; set; }
        public List<GroupTraining> GroupTrainings { get; set; }
        public List<IndividualTraining> IndividualTrainings { get; set; }
    }
}