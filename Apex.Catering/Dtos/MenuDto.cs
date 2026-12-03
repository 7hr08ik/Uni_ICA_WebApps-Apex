using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.Dtos
{
    /// <summary>
    /// Represents a menu and its associated food items.
    /// </summary>
    /// <remarks>A menu can contain multiple food items.</remarks>
    public class MenuDto
    {
        public int MenuId { get; set; }
        [MinLength(1), MaxLength(50)]
        public string MenuName { get; set; } = string.Empty;

        // Add relationship to FoodItem - (One to many)
        // List on the PK side of the relationship, as a Menu can have many FoodItems
        public List<FoodItemDto> Items { get; set; } = new();
    }
}
