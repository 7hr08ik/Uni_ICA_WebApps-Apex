using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Dtos
{
    public class FoodBookingDto
    {
        public int FoodBookingId { get; set; }

        public int ClientReferenceId { get; set; }

        public int NumberOfGeusts { get; set; }

        public int MenuId { get; set; }
    }
}