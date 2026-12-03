namespace Apex.Catering.Dtos
{
    /// <summary>
    /// A DTO is the interface between the WebApp and the DB.
    /// These are the isntructions for the IO between the Web API and the database.
    /// 
    /// </summary>
    /// <remarks>This DTO represents food booking data.</remarks>
    public class FoodBookingDto
    {
        public int FoodBookingId { get; set; }
        public int ClientReferenceId { get; set; }
        public int NumberOfGuests { get; set; }
        public int MenuId { get; set; }
    }
}
