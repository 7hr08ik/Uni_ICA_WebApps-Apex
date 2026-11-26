using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class FoodItem
    {
        // FoodItemId int
        public int FoodItemId { get; set; }

        // Description Max(50)
        [MaxLength(50)]
        public required string Description { get; set; }

        // UnitPrice Float
        public float UnitPrice { get; set; }

        // Add relationship to MenuFoodItem
        public List<MenuFoodItem> MenuFoodItems { get; set; } = new List<MenuFoodItem>();
    }
}
