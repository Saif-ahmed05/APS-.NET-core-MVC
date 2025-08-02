using CarRentalSystemSeparation.Enums;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystemSeparation.ViewModels
{
    public class UserViewModel
    {
        /*public int UserId { get; set; }
        public string Username { get; set; }
        public UserRole Role { get; set; }*/

        public int UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public UserRole Role { get; set; }
    }
}
