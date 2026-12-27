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

    [BindProperty(SupportsGet = true)]
    public int? EventId { get; set; }

    public async Task OnGetAsync()
    {
        // When arriving straight from event creation, pre-fill the client reference.
        if (EventId.HasValue)
        {
            FoodBooking.ClientReferenceId = EventId.Value;
        }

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

        // Move to guest booking, with the EventId already picked.
        return RedirectToPage("/GuestPages/Book", new { SelectedEventId = FoodBooking.ClientReferenceId });
    }
}
