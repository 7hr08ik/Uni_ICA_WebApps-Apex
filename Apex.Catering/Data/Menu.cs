using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Apex.Catering.Data
{
    public class Menu
    {
        // MenuId = int
        [Key]
        public int MenuId { get; set; }

        // MenuName = char(50)
        [MaxLength(50)]
        public required string MenuName { get; set; }

        // Add relationship to FoodBooking
        // List on the PK side of the relationship, as a Menu can have many FoodBookings
        public List<FoodBooking>? FoodBookings { get; set; } = new();

        // Add relationship to MenuFoodItem
        // List on the PK side of the relationship, as a Menu can have many MenuFoodItems
        public List<MenuFoodItem>? MenuFoodItems { get; set; } = new();

    }
}
