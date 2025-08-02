using CarRentalSystemSeparation.Enums;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystemSeparation.ViewModels
{
    public class RegisterViewModel
    {
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required]
        [Display(Name = "Role")]
        public UserRole Role { get; set; }
    }
}
