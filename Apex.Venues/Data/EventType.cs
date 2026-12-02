using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Apex.Venues.Data
{
    public class EventType
    {

        [MinLength(3), MaxLength(3)]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        public List<Suitability>? SuitableVenues { get; set; }

        // Add relationship to Event - (One to many)
        // List on the PK side of the relationship
        //public List<EventId>? Events { get; set; } = new();
    }
}
