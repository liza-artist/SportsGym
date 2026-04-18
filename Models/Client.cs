namespace SportsGym.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public ICollection<IndividualTraining> IndividualTrainings { get; set; }
        public ICollection<GroupTrainingRegistration> GroupTrainings { get; set; }
    }
}