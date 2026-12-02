using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class MenuFoodItem
    {
        // MenuId
        public int MenuId { get; set; }

        // FoodItemId
        public int FoodItemId { get; set; }

        // Add relationship Menu - (Many side)
        public Menu? Menu { get; set; }

        // Add relationship FoodItem - (Many side)
        public FoodItem? FoodItem { get; set; }
    }
}
