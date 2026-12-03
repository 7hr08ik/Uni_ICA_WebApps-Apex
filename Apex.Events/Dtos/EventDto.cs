namespace Apex.Events.Dtos
{
    /// <summary>
    /// Represents event details transferred between application layers.
    /// </summary>
    public class EventDto
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string EventTypeId { get; set; } = string.Empty;
        public string? VenueCode { get; set; }
        public string? ReservationReference { get; set; }
        public bool IsCancelled { get; set; } // Allows for soft-deletes
        public int StaffCount { get; set; }
        public int GuestCount { get; set; }
    }
}
