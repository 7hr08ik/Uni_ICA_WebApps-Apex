using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    public class Guest
    {
        // GuestId = int
        public int GuestId { get; set; }

        // FirstName = string
        [MinLength(1), MaxLength(50)]
        public string FirstName { get; set; }

        // LastName = string
        [MinLength(1), MaxLength(50)]
        public string LastName { get; set; }

        // Email = string
        [EmailAddress]
        [MinLength(5), MaxLength(50)]
        public string? Email { get; set; }

        // Phone = string
        [Phone]
        [MinLength(10), MaxLength(15)]
        public string? Phone { get; set; }

        // IsAnonymised = bool
        public bool IsAnonymised { get; set; }

        // Add relationship to GuestBooking - (One to many)
        // List on the PK side of the relationship
        public List<GuestBooking>? GuestBookings { get; set; } = new();
    }
}
