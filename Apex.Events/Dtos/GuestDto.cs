namespace Apex.Events.Dtos
{
    /// <summary>
    /// Represents a guest and associated bookings.
    /// </summary>
    public class GuestDto
    {
        public int GuestId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsAnonymised { get; set; }

        // Add relationship to GuestBooking - (One to many)
        // List on the PK side of the relationship
        public List<GuestBookingDto> Bookings { get; set; } = new();
    }
}
