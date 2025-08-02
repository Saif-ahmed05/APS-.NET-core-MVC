using System.ComponentModel.DataAnnotations;

namespace CarRentalSystemSeparation.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required, MaxLength(100)]
        public string CarName { get; set; }

        [Required, MaxLength(50)]
        public string CarModel { get; set; }

        [Required, MaxLength(200)]
        public string ImageUrl { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        // Navigation property
        public ICollection<Booking>? Bookings { get; set; }
    }
}
