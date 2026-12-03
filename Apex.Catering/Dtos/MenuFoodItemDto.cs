namespace Apex.Catering.Dtos
{
    /// <summary>
    /// Represents the association between a menu and a food item.
    /// </summary>
    public class MenuFoodItemDto
    {
        public int MenuId { get; set; }
        public int FoodItemId { get; set; }
    }
}
