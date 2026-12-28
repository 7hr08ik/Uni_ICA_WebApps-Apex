namespace Apex.Events.Dtos
{
    // Matches JSON from GET api/Menus (MenuDto: MenuId, MenuName, Items[])
    public class MenuDto
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public List<FoodItemDto> Items { get; set; } = new();
    }

    // Matches JSON from GET api/FoodItems (FoodItemDto: FoodItemId, Description, UnitPrice)
    public class FoodItemDto
    {
        public int FoodItemId { get; set; }
        public string? Description { get; set; }
        public float UnitPrice { get; set; }
    }

    // Matches JSON from GET api/FoodBookings (FoodBookingDto: FoodBookingId, ClientReferenceId, NumberOfGuests, MenuId)
    public class FoodBookingDto
    {
        public int FoodBookingId { get; set; }
        public int ClientReferenceId { get; set; }
        public int NumberOfGuests { get; set; }
        public int MenuId { get; set; }
    }

    // Matches JSON from POST api/MenuFoodItems (MenuFoodItem: MenuId, FoodItemId)
    public class MenuFoodItemDto
    {
        public int MenuId { get; set; }
        public int FoodItemId { get; set; }
    }
}