namespace Apex.Catering.Data
{
    public class FoodBooking
    {
        // FoodBookingId
        public required int FoodBookingId { get; set; }

        // ClientReferenceId
        public required int ClientReferenceId { get; set; }

        // NumberOfGuests
        public int NumberOfGuests { get; set; }

        //MenuId
        public int MenuId { get; set; }

        // Add relationship to Menu - (Many side)
        // ? on the recieving end of the relationship to allow for null values, as a FoodBooking may not have a Menu assigned yet
        public Menu? Menu { get; set; }

        // Add relationship to Event - (One optional to one)
        //public using Apex.Events.Data.Event? Event { get; set; }
    }
}
