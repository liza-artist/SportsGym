using System.ComponentModel.DataAnnotations;

namespace SportsGym.ViewModels
{
    public class CreateTrainerViewModel
    {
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
        [Display(Name = "Email (логин)")]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Телефон")]
        public string PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        [Display(Name = "Подтверждение пароля")]
        public string ConfirmPassword { get; set; }

        [Required]
        [Display(Name = "Статус тренера")]
        public string Status { get; set; }

        [Required]
        [Display(Name = "Специализация")]
        public string Specialization { get; set; }

        [Display(Name = "График работы")]
        public string WorkSchedule { get; set; }
    }
}