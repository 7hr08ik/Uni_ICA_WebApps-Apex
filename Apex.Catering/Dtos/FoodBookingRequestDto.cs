using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Dtos
{
    public class FoodBookingRequestDto
    {
        [Required]
        public int FoodBookingId { get; set; }

        [Required]
        public int ClientReferenceId { get; set; }
    }
}
