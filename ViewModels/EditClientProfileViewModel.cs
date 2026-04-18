// ViewModels/EditClientProfileViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace SportsGym.ViewModels
{
    public class EditClientProfileViewModel
    {
        public int ClientId { get; set; }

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
    }
}