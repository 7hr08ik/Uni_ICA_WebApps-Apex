namespace Apex.Events.Dtos
{
    /// <summary>
    /// Represents a guest's attendance status for an event booking.
    /// </summary>
    public class GuestBookingDto
    {
        public int EventId { get; set; }
        public int GuestId { get; set; }
        public bool IsAttending { get; set; }
    }
}
