using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class MenuFoodItem
    {
        // MenuId = int
        [Key]
        public int MenuId { get; set; }

        // FoodItemId = 
        [Key]
        public int FoodItemId { get; set; }
        
        // Add relationship Menu
        public Menu? Menu { get; set; }

        // Add relationship FoodItem
        public FoodItem? FoodItem { get; set; }
    }
}
