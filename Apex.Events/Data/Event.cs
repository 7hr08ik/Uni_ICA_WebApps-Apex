using Apex.Venues.Data;
using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    public class Event
    {
        // EventId
        [Required]
        public int EventId { get; set; }

        // Title
        [Required]
        [MinLength(1), MaxLength(100)]
        public string Title { get; set; }

        // Event Date
        [Required]
        public DateTime EventDate { get; set; }

        // Event TypeId
        [Required]
        [MinLength(3), MaxLength(3)]
        public string EventTypeId { get; set; }

        // ReservationRefernece
        [MinLength(13), MaxLength(13)]
        public string? ReservationReference { get; set; }

        // VenueCode
        [MinLength(3), MaxLength(3)]
        public string? VenueCode { get; set; }

        // IsCancelled = bool
        [Required]
        public bool IsCancelled { get; set; }

        // Add relationship to Staffing - (One to many)
        // List on the PK side of the relationship
        public List<Staffing>? Staffings { get; set; } = new();

        // Add relationship to GuestBooking - (One to many)
        // List on the PK side of the relationship
        public List<GuestBooking>? GuestBookings { get; set; } = new();

        // Add relationship to EventType - (Many side)
        public EventType? EventTypes { get; set; }

        // Add relationship to Reservation - (One to one optional)
        public Reservation? Reservations { get; set; }

        // Add relationship to FoodBooking - (One to one optional)
        //public FoodBooking? FoodBookings { get; set; }
    }
}
