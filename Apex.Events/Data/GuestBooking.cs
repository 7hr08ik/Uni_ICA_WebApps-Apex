namespace Apex.Events.Data
{
    public class GuestBooking
    {
        // Event ID
        public int EventId { get; set; }

        // Guest ID
        public int GuestId { get; set; }

        // Is Attending?
        public bool IsAttending { get; set; }

        // Add relationship to Event - (Many side)
        public Event? Event { get; set; }

        // Add relationship to Guest - (Many side)
        public Guest? Guest { get; set; }

    }
}
