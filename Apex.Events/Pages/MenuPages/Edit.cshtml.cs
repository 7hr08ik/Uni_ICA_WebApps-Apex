using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.MenuPages;

public class EditModel : PageModel
{
    private readonly CateringService _cateringService;

    public EditModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    // The menu being edited (its name), plus the food items ticked for it.
    [BindProperty]
    public MenuDto Menu { get; set; } = new();

    [BindProperty]
    public List<int> SelectedFoodItemIds { get; set; } = new();

    // All food items offered as tick boxes.
    public IList<FoodItemDto> FoodItems { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? menuId)
    {
        if (menuId is null)
        {
            return NotFound();
        }

        var menu = await _cateringService.GetMenuAsync(menuId.Value);
        if (menu is null)
        {
            return NotFound();
        }

        Menu = menu;

        // Pre-tick the items the menu already has.
        SelectedFoodItemIds = menu.Items.Select(i => i.FoodItemId).ToList();

        await GetData();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? menuId)
    {
        if (!ModelState.IsValid)
        {
            // Keep what the user typed and ticked so the form re-renders with their choices intact.
            await GetData();
            return Page();
        }

        if (menuId is null)
        {
            return NotFound();
        }

        var success = await _cateringService.UpdateMenuAsync(menuId.Value, Menu);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Could not update the menu. Is the Catering API running?");
            await GetData();
            return Page();
        }

        // Sync the food items
        var current = await _cateringService.GetMenuAsync(menuId.Value);
        var currentItemIds = current?.Items.Select(i => i.FoodItemId).ToList() ?? new List<int>();

        foreach (var foodItemId in SelectedFoodItemIds.Except(currentItemIds))
        {
            await _cateringService.CreateMenuFoodItemAsync(new MenuFoodItemDto
            {
                MenuId = menuId.Value,
                FoodItemId = foodItemId
            });
        }

        foreach (var foodItemId in currentItemIds.Except(SelectedFoodItemIds))
        {
            await _cateringService.DeleteMenuFoodItemAsync(menuId.Value, foodItemId);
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