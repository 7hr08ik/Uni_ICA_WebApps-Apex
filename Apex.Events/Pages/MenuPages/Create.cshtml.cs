using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.MenuPages;

public class CreateModel : PageModel
{
    private readonly CateringService _cateringService;

    public CreateModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    // The menu being created (its name), plus the food items ticked for it.
    [BindProperty]
    public MenuDto Menu { get; set; } = new();

    [BindProperty]
    public List<int> SelectedFoodItemIds { get; set; } = new();

    // All food items offered as tick boxes.
    public IList<FoodItemDto> FoodItems { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await GetData();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            // Keep what the user typed and ticked so the form re-renders with their choices intact.
            await GetData();
            return Page();
        }

        var created = await _cateringService.CreateMenuAsync(Menu);
        if (created is null)
        {
            ModelState.AddModelError(string.Empty, "Could not create the menu. Is the Catering API running?");
            await GetData();
            return Page();
        }

        // Match each ticked food item with the new menu.
        foreach (var foodItemId in SelectedFoodItemIds)
        {
            await _cateringService.CreateMenuFoodItemAsync(new MenuFoodItemDto
            {
                MenuId = created.MenuId,
                FoodItemId = foodItemId
            });
        }

        return RedirectToPage("./Index");
    }

    // Helper function
    // Load the food items offered as tick boxes.
    private async Task GetData()
    {
        FoodItems = await _cateringService.GetFoodItemsAsync() ?? new List<FoodItemDto>();
    }
}