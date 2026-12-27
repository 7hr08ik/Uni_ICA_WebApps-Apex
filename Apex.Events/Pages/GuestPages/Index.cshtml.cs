using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.GuestPages;

public class IndexModel : PageModel
{
    private readonly GuestService _guestService;

    public IndexModel(GuestService guestService)
    {
        _guestService = guestService;
    }

    public IList<Guest> Guests { get; set; } = default!;

    // List needed for table view
    public int TotalGuests { get; private set; }

    public async Task OnGetAsync()
    {
        // All guests, each with their bookings included.
        Guests = await _guestService.GetAllGuests();
        TotalGuests = Guests.Count; // Send to TotalGuests
    }

    // Count Attended events
    public int GetAttendedBookingCount(Guest guest) =>
        guest.GuestBookings?.Count(booking => booking.IsAttending) ?? 0;
}