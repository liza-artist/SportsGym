namespace SportsGym.Models
{
    public class GroupTrainingRegistration
    {
        public int Id { get; set; }
        public int GroupTrainingId { get; set; }
        public GroupTraining GroupTraining { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}