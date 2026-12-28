using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.FoodItemPages;

public class DeleteModel : PageModel
{
    private readonly CateringService _cateringService;

    public DeleteModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    [BindProperty]
    public FoodItemDto FoodItem { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? foodItemId)
    {
        if (foodItemId is null)
        {
            return NotFound();
        }

        var item = await _cateringService.GetFoodItemAsync(foodItemId.Value);
        if (item is null)
        {
            return NotFound();
        }

        FoodItem = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? foodItemId)
    {
        if (foodItemId is null)
        {
            return NotFound();
        }

        var success = await _cateringService.DeleteFoodItemAsync(foodItemId.Value);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Could not delete the food item. Is the Catering API running?");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}