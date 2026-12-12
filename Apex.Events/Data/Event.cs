using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    /// <summary>
    /// Represents an event.
    /// </summary>
    public class Event
    {
        public int EventId { get; set; }
        [MinLength(1), MaxLength(100)]
        public required string Title { get; set; }
        [Required]
        public DateTime EventDate { get; set; }
        [Required, MinLength(3), MaxLength(3)]
        public string EventTypeId { get; set; }
        [MinLength(13), MaxLength(13)]
        public string? ReservationReference { get; set; }
        [Required, MinLength(5), MaxLength(5)]
        public string? VenueCode { get; set; }
        public bool IsCancelled { get; set; } // Allows for soft-deletes

        // Add relationship to Staffing - (One to many)
        // List on the PK side of the relationship
        public List<Staffing>? Staffings { get; set; } = new();

        // Add relationship to GuestBooking - (One to many)
        // List on the PK side of the relationship
        public List<GuestBooking>? GuestBookings { get; set; } = new();

        // Add relationship to EventType - (Many side)
        //public Venues.Data.EventType? EventTypes { get; set; }

        // Add relationship to Reservation - (One to one optional)
        //public Venues.Data.Reservation? Reservations { get; set; }

        // Add relationship to FoodBooking - (One to one optional)
        //public Catering.Data.FoodBooking? FoodBookings { get; set; }
    }
}
