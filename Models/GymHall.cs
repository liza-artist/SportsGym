
namespace SportsGym.Models
{
    public class GymHall
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public int Capacity { get; set; }
        public ICollection<GroupTraining> GroupTrainings { get; set; }
    }
}