
using System.Collections.Generic;
using SportsGym.Models;

namespace SportsGym.ViewModels
{
    public class MyTrainingsViewModel
    {
        public List<IndividualTraining> IndividualTrainings { get; set; }
        public List<GroupTrainingRegistration> GroupRegistrations { get; set; }
    }
}