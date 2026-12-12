using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.FoodBookingPages;

public class CreateModel : PageModel
{
    private readonly CateringService _cateringService;

    public CreateModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    public List<MenuDto> Menus { get; set; } = new();
    public string? CateringError { get; set; }
    public string? SuccessMessage { get; set; }

    [BindProperty]
    public FoodBookingDto FoodBooking { get; set; } = new();

    public async Task OnGetAsync()
    {
        Menus = await _cateringService.GetMenusAsync() ?? new();
        if (Menus.Count == 0)
        {
            CateringError = "Could not load menus from the Catering API. Is the Catering service running?";
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Menus = await _cateringService.GetMenusAsync() ?? new();
            return Page();
        }

        var created = await _cateringService.CreateFoodBookingAsync(FoodBooking);
        if (created is null)
        {
            CateringError = "Could not create the food booking. Is the Catering service running?";
            Menus = await _cateringService.GetMenusAsync() ?? new();
            return Page();
        }

        SuccessMessage = $"Food booking created with id {created.FoodBookingId}.";
        return RedirectToPage("./Index");
    }
}
