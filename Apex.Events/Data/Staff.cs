using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    /// <summary>
    /// Represents a staff member.
    /// </summary>
    public class Staff
    {
        public int StaffId { get; set; }
        [MinLength(1), MaxLength(50)]
        public required string FirstName { get; set; }
        [MinLength(1), MaxLength(50)]
        public required string LastName { get; set; }
        [EmailAddress]
        [MinLength(5), MaxLength(50)]
        public string? Email { get; set; }
        [Phone]
        [MinLength(10), MaxLength(15)]
        public string? Phone { get; set; }
        public required string Role { get; set; }
        public bool IsFirstAider { get; set; }
        public bool IsUnavailable { get; set; } // True when staff are on holiday or have left the company

        // Add relationship to Staffing - (One to many)
        // List on the PK side of the relationship
        public List<Staffing>? Staffings { get; set; } = new();
    }
}
