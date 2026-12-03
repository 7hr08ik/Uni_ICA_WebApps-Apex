namespace Apex.Events.Data
{
    /// <summary>
    /// Represents a guest's attendance for an event.
    /// </summary>
    public class GuestBooking
    {
        public int EventId { get; set; }
        public int GuestId { get; set; }
        public bool IsAttending { get; set; }

        // Add relationship to Event - (Many side)
        public Event? Event { get; set; }

        // Add relationship to Guest - (Many side)
        public Guest? Guest { get; set; }

    }
}
