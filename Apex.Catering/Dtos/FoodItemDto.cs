namespace Apex.Catering.Dtos
{
    /// <summary>
    /// Represents a food item.
    /// </summary>
    public class FoodItemDto
    {
        public int FoodItemId { get; set; }
        public string? Description { get; set; }
        public float UnitPrice { get; set; }
    }
}
