using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    /// <summary>
    /// Represents the association between a menu and a food item.
    /// </summary>
    public class MenuFoodItem
    {
        public int MenuId { get; set; }
        public int FoodItemId { get; set; }

        // Add relationship Menu - (Many side)
        public Menu? Menu { get; set; }

        // Add relationship FoodItem - (Many side)
        public FoodItem? FoodItem { get; set; }
    }
}
