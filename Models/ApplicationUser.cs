using Microsoft.AspNetCore.Identity;

namespace SportsGym.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } // "Male", "Female"
        // Телефон и Email уже есть в IdentityUser
    }
}