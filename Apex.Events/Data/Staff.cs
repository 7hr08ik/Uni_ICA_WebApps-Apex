using System.ComponentModel.DataAnnotations;

namespace Apex.Events.Data
{
    public class Staff
    {
        // StaffID
        [Required]
        public int StaffId { get; set; }

        // first name of staff member
        [Required]
        [MinLength(1), MaxLength(50)]
        public string FirstName { get; set; }

        // last name of staff member
        [Required]
        [MinLength(1), MaxLength(50)]
        public string LastName { get; set; }

        //email address of staff member
        [Required]
        [EmailAddress]
        [MinLength(5), MaxLength(50)]
        public string? Email { get; set; }

        // phone number of staff member
        [Required]
        [Phone]
        [MinLength(10), MaxLength(15)]
        public string? Phone { get; set; }

        // Role of staff member
        [Required]
        public string Role { get; set; }

        // is firstaider
        [Required]
        public bool IsFirstAider { get; set; }

        // Add relationship to Staffing - (One to many)
        // List on the PK side of the relationship
        public List<Staffing>? Staffing { get; set; } = new();
    }
}
