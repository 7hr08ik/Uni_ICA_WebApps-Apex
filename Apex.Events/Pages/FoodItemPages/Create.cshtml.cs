using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.FoodItemPages;

public class CreateModel : PageModel
{
    private readonly CateringService _cateringService;

    public CreateModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    [BindProperty]
    public FoodItemDto FoodItem { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var created = await _cateringService.CreateFoodItemAsync(FoodItem);
        if (created is null)
        {
            ModelState.AddModelError(string.Empty, "Could not create the food item. Is the Catering API running?");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}