using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.GuestPages;

public class DetailsModel : PageModel
{
    private readonly GuestService _guestService;

    public DetailsModel(GuestService guestService)
    {
        _guestService = guestService;
    }

    public Guest Guest { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? guestid)
    {
        // List guest's bookings and the events they booked.
        var guest = guestid.HasValue
            ? await _guestService.GetGuestBookings(guestid.Value)
            : null; // A missing id matches no guest

        if (guest is null)
        {
            return NotFound();
        }
        else
        {
            Guest = guest;
        }

        return Page();
    }
}