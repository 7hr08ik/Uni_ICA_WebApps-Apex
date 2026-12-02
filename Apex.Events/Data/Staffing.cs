using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    public class Staffing
    {
        // Event ID
        [Required]
        public int EventId { get; set; }

        // Staff ID
        [Required]
        public int StaffId { get; set; }

        // Add relationship to Staff - (Many side)
        public Staff? Staff { get; set; }

        // Add relationship to Event - (Many side)
        public Event? Event { get; set; }
    }
}
