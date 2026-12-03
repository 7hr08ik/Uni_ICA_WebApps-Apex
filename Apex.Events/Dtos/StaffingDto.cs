namespace Apex.Events.Dtos
{
    /// <summary>
    /// Represents the association between an event and a staff member.
    /// </summary>
    public class StaffingDto
    {
        public int EventId { get; set; }
        public int StaffId { get; set; }
    }
}
