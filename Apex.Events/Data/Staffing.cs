namespace Apex.Events.Data
{
    /// <summary>
    /// Represents the staffing assignment for an event and a staff member.
    /// </summary>
    public class Staffing
    {
        public int EventId { get; set; }
        public int StaffId { get; set; }

        // Add relationship to Staff - (Many side)
        public Staff? Staff { get; set; }

        // Add relationship to Event - (Many side)
        public Event? Event { get; set; }
    }
}
