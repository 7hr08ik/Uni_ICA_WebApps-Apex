namespace Apex.Events.Dtos
{
    /// <summary>
    /// Represents the details of an event, including its type, date, venue, reservation, cancellation status, staff,
    /// and guests.
    /// </summary>
    public class EventDetailDto
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string EventTypeId { get; set; } = string.Empty;
        public string? VenueCode { get; set; }
        public string? ReservationReference { get; set; }
        public bool IsCancelled { get; set; } // Allows for soft-deletes

        // Add relationship to Staff - (One to many)
        public List<StaffDto> Staff { get; set; } = new();

        // Add relationship to Guest - (One to many)
        public List<GuestDto> Guests { get; set; } = new();
    }
}
