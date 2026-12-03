using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    /// <summary>
    /// Represents a menu available for food bookings.
    /// </summary>
    /// <remarks>A menu can contain multiple food bookings and menu food items.</remarks>
    public class Menu
    {
        public int MenuId { get; set; }
        [MinLength(1), MaxLength(50)]
        public required string MenuName { get; set; }

        // Add relationship to FoodBooking - (One to many)
        // List on the PK side of the relationship, as a Menu can have many FoodBookings
        public List<FoodBooking>? FoodBookings { get; set; } = new();

        // Add relationship to MenuFoodItem - (One to many)
        // List on the PK side of the relationship, as a Menu can have many MenuFoodItems
        public List<MenuFoodItem>? MenuFoodItems { get; set; } = new();

    }
}
