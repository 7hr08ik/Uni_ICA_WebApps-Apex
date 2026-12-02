using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class FoodItem
    {
        // FoodItemId = int
        public int FoodItemId { get; set; }

        // Description Max length = 50
        [MinLength(1), MaxLength(50)]
        public string? Description { get; set; }

        // UnitPrice = Float
        public float UnitPrice { get; set; }

        // Add relationship to MenuFoodItem - (One to many)
        // List on the PK side of the relationship, as a FoodItem can have many MenuFoodItems
        public List<MenuFoodItem>? MenuFoodItems { get; set; } = new();
    }
}
