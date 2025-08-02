using CarRentalSystemSeparation.Enums;
using System.ComponentModel.DataAnnotations;

namespace CarRentalSystemSeparation.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(50)]
        public string Password { get; set; }

        [Required]
        public UserRole Role { get; set; }

        // Navigation property
        public ICollection<Booking>? Bookings { get; set; }
    }
}
