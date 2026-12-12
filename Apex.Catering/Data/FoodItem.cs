using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    /// <summary>
    /// Represents a food item available on a menu.
    /// </summary>
    public class FoodItem
    {
        public int FoodItemId { get; set; }
        [MinLength(1), MaxLength(50)]
        public string Description { get; set; } = string.Empty;
        public float UnitPrice { get; set; }

        // Add relationship to MenuFoodItem - (One to many)
        // List on the PK side of the relationship, as a FoodItem can have many MenuFoodItems
        public List<MenuFoodItem>? MenuFoodItems { get; set; } = new();
    }
}
