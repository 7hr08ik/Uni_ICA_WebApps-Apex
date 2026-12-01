using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class FoodBooking
    {
        // FoodBookingId = int
        [Key]
        public required int FoodBookingId { get; set; }

        // ClientReferenceId = int
        public required int ClientReferenceId { get; set; }

        // NumberOfGuests = int
        public int NumberOfGuests { get; set; }

        //MenuId = int
        public int MenuId { get; set; }

        // Add relationship to Menu
        // ? on the recieving end of the relationship to allow for null values, as a FoodBooking may not have a Menu assigned yet
        public Menu? Menu { get; set; }
    }
}
