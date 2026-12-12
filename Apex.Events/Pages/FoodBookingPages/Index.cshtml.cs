using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.FoodBookingPages;

public class IndexModel : PageModel
{
    private readonly CateringService _cateringService;

    public IndexModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    public List<FoodBookingDto> FoodBookings { get; set; } = new();
    public string? CateringError { get; set; }

    public async Task OnGetAsync()
    {
        FoodBookings = await _cateringService.GetFoodBookingsAsync() ?? new();
        if (FoodBookings.Count == 0)
        {
            CateringError = "Could not load food bookings from the Catering API. Is the Catering service running?";
        }
    }
}
