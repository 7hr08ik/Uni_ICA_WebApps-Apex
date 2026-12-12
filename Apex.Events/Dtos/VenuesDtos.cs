using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Dtos
{
    // Matches JSON from GET api/EventTypes
    public class EventTypeDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
    }

    // Matches JSON from GET api/Availability (anonymous object: Venue.Code, Venue.Name, Venue.Description, Venue.Capacity, Date, CostPerHour)
    public class AvailabilityDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public DateTime Date { get; set; }
        public double CostPerHour { get; set; }
    }

    // Matches JSON from GET api/Reservations/{reference}
    public class ReservationDto
    {
        public string Reference { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string VenueCode { get; set; } = string.Empty;
        public DateTime WhenMade { get; set; }
        public VenueDto Venue { get; set; } = new();
    }

    public class VenueDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Capacity { get; set; }
    }
    /// <summary>Request body for creating a reservation (POST api/Reservations).</summary>
    public class ReservationPostDto
    {
        [Required]
        public DateTime EventDate { get; set; }

        [Required, MinLength(5), MaxLength(5)]
        public string VenueCode { get; set; } = string.Empty;
    }
}
