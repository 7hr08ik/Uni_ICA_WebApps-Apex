using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Data
{
    public class Menu
    {
        // MenuId int
        public int MenuId { get; set; }

        // MenuName char(50)
        [MaxLength(50)]
        public required string MenuName { get; set; }

        // Add relationship to MenuFoodItem 
        public List<MenuFoodItem> MenuFoodItems { get; set; } = new List<MenuFoodItem>();

        // Add relationship to FoodBooking
        public List<FoodBooking> FoodBookings { get; set; } = new List<FoodBooking>();

    }
}
