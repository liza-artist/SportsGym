
using System.ComponentModel.DataAnnotations;

namespace SportsGym.ViewModels
{
    public class EditTrainerProfileViewModel
    {
        public int TrainerId { get; set; }

        [Required]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Дата рождения")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Display(Name = "Пол")]
        public string Gender { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Телефон")]
        public string PhoneNumber { get; set; }

        [Required]
        [Display(Name = "Статус")]
        public string Status { get; set; } // "Тренер", "Старший тренер" и т.д.

        [Required]
        [Display(Name = "Специализация")]
        public string Specialization { get; set; }

        [Display(Name = "График работы")]
        public string WorkSchedule { get; set; }
    }
}