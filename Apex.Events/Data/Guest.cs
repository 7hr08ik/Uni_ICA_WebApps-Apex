using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    public class Guest
    {
        // GuestId = int
        public int GuestId { get; set; }

        // FirstName = string
        [Required]
        [MinLength(1), MaxLength(50)]
        public string FirstName { get; set; }

        // LastName = string
        [Required]
        [MinLength(1), MaxLength(50)]
        public string LastName { get; set; }

        // Email = string
        [Required]
        [EmailAddress]
        [MinLength(5), MaxLength(50)]
        public string? Email { get; set; }

        // Phone = string
        [Required]
        [Phone]
        [MinLength(10), MaxLength(15)]
        public string? Phone { get; set; }

        // IsAnonymised = bool
        [Required]
        public bool IsAnonymised { get; set; }

        // Add relationship to GuestBooking - (One to many)
        // List on the PK side of the relationship
        public List<GuestBooking>? GuestBookings { get; set; } = new();

    }
}
