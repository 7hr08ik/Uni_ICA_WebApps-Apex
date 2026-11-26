namespace Apex.Catering.Data
{
    public class FoodBooking
    {
        // FoodBookingId int
        public int FoodBookingId { get; set; }

        // ClientReferenceId int
        public int ClientReferenceId { get; set; }

        // NumberOfGuests int
        public int NumberOfGuests { get; set; }

        //MenuId int
        public int MenuId { get; set; }

        // Add relationship to Menu
        public Menu Menu { get; set; } = null!;

    }
}
