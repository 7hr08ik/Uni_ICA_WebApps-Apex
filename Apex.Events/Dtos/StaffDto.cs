namespace Apex.Events.Dtos
{
    /// <summary>
    /// Represents a staff member and their upcoming events.
    /// </summary>
    public class StaffDto
    {
        public int StaffId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsFirstAider { get; set; }
        public bool IsUnavailable { get; set; }

        // Add relationship to Event - (One to many)
        // List on the PK side of the relationship
        public List<EventDto> UpcomingEvents { get; set; } = new();
    }
}
