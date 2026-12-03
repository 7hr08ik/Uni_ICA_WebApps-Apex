using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Dtos
{
    /// <summary>
    /// Represents a request to book food service.  
    /// </summary>
    public class FoodBookingRequestDto
    {
        [Required]
        public int ClientReferenceId { get; set; }
        [Required]
        public int NumberOfGuests { get; set; }
        [Required]
        public int MenuId { get; set; }
    }
}
