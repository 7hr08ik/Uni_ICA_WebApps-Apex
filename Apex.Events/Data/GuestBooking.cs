using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    public class GuestBooking
    {
        // Event ID
        [Required]
        public int EventId { get; set; }

        // Guest ID
        [Required]
        public int GuestId { get; set; }

        // Is Attending?
        [Required]
        public bool IsAttending { get; set; }

        // Add relationship to Event - (Many side)
        public Event? Event { get; set; }

        // Add relationship to Guest - (Many side)
        public Guest? Guest { get; set; }

    }
}
