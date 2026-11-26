using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class MenuFoodItem
    {
        // MenuId int
        public int MenuId { get; set; }

        // FoodItemId int
        public int FoodItemId { get; set; }

        // Add relationship to Menu
        public Menu Menu { get; set; } = null!;

        // Add relationship to FoodItem
        public FoodItem FoodItem { get; set; } = null!;

    }
}
