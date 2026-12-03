using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    /// <summary>
    /// Represents a guest and their contact information.
    /// </summary>
    /// <remarks>Includes optional contact information and associated bookings.</remarks>
    public class Guest
    {
        public int GuestId { get; set; }
        [MinLength(1), MaxLength(50)]
        public required string FirstName { get; set; }
        [MinLength(1), MaxLength(50)]
        public required string LastName { get; set; }
        [EmailAddress]
        [MinLength(5), MaxLength(50)]
        public string? Email { get; set; }
        [Phone]
        [MinLength(10), MaxLength(15)]
        public string? Phone { get; set; }
        public bool IsAnonymised { get; set; } // When active changes the guest's personal information to anonymised values for privacy reasons.

        // Add relationship to GuestBooking - (One to many)
        // List on the PK side of the relationship
        public List<GuestBooking>? GuestBookings { get; set; } = new();
    }
}
