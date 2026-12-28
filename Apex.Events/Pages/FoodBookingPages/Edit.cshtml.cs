using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.FoodBookingPages;

public class EditModel : PageModel
{
    private readonly CateringService _cateringService;

    public EditModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    [BindProperty]
    public FoodBookingDto FoodBooking { get; set; } = new();

    public List<MenuDto> Menus { get; set; } = new();
    public string? CateringError { get; set; }

    public async Task<IActionResult> OnGetAsync(int? foodBookingId)
    {
        if (foodBookingId is null)
        {
            return NotFound();
        }

        var booking = await _cateringService.GetFoodBookingAsync(foodBookingId.Value);
        if (booking is null)
        {
            return NotFound();
        }

        FoodBooking = booking;
        Menus = await _cateringService.GetMenusAsync() ?? new();
        if (Menus.Count == 0)
        {
            CateringError = "Could not load menus from the Catering API. Is the Catering service running?";
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? foodBookingId)
    {
        if (!ModelState.IsValid)
        {
            Menus = await _cateringService.GetMenusAsync() ?? new();
            return Page();
        }

        if (foodBookingId is null)
        {
            return NotFound();
        }

        var success = await _cateringService.UpdateFoodBookingAsync(foodBookingId.Value, FoodBooking);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Could not update the food booking. Is the Catering API running?");
            Menus = await _cateringService.GetMenusAsync() ?? new();
            return Page();
        }

        return RedirectToPage("./Index");
    }
}