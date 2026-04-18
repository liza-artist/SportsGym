
using System;

namespace SportsGym.ViewModels
{
    public class GroupScheduleViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateTime { get; set; }
        public int DurationMinutes { get; set; }
        public string TrainerFullName { get; set; }
        public string GymHallName { get; set; }
        public int MaxParticipants { get; set; }
        public int AvailableSlots { get; set; }
        public bool IsRegistered { get; set; }
    }
}