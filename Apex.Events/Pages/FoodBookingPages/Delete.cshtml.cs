using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.FoodBookingPages;

public class DeleteModel : PageModel
{
    private readonly CateringService _cateringService;

    public DeleteModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    [BindProperty]
    public FoodBookingDto FoodBooking { get; set; } = new();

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
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? foodBookingId)
    {
        if (foodBookingId is null)
        {
            return NotFound();
        }

        var success = await _cateringService.DeleteFoodBookingAsync(foodBookingId.Value);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Could not delete the food booking. Is the Catering API running?");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}