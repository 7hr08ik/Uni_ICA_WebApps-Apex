using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Apex.Catering.Data
{
    public class FoodItem
    {
        // FoodItemId = int
        [Key]
        public int FoodItemId { get; set; }

        // Description Max length = 50
        [MaxLength(50)]
        public string? Description { get; set; }

        // UnitPrice = Float
        public float UnitPrice { get; set; }

        // Add relationship to MenuFoodItem
        // List on the PK side of the relationship, as a FoodItem can have many MenuFoodItems
        public List<MenuFoodItem>? MenuFoodItems { get; set; } = new();
    }
}
