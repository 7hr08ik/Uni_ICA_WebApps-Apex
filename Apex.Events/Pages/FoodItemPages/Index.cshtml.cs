using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.FoodItemPages;

public class IndexModel : PageModel
{
    private readonly CateringService _cateringService;

    public IndexModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    public IList<FoodItemDto> FoodItems { get; set; } = default!;

    public async Task OnGetAsync()
    {
        // All food items, for the table view.
        FoodItems = await _cateringService.GetFoodItemsAsync() ?? new List<FoodItemDto>();
    }
}