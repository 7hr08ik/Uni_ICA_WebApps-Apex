namespace Apex.Catering.Data
{
    /// <summary>
    /// Represents a food booking for an event.
    /// </summary>
    /// <remarks>Contains the client reference, guest count, and optional menu assignment.</remarks>
    public class FoodBooking
    {
        public required int FoodBookingId { get; set; }
        public required int ClientReferenceId { get; set; }
        public int NumberOfGuests { get; set; }
        public int MenuId { get; set; }

        // Add relationship to Menu - (Many side)
        // ? on the recieving end of the relationship to allow for null values, as a FoodBooking may not have a Menu assigned yet
        public Menu? Menu { get; set; }

        // Add relationship to Event - (One optional to one)
        //public using Apex.Events.Data.Event? Event { get; set; }
    }
}
