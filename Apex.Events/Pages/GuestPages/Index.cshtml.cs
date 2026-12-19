using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.GuestPages;

public class IndexModel : PageModel
{
    private readonly EventsDbContext _context;

    public IndexModel(EventsDbContext context)
    {
        _context = context;
    }

    public IList<Guest> Guests { get; set; } = default!;

    // List needed for table view
    public int TotalGuests { get; private set; }

    public async Task OnGetAsync()
    {
        // Count each guest's bookings.
        Guests = await _context.Guests
            .Include(guest => guest.GuestBookings)
            .ToListAsync();
        TotalGuests = Guests.Count; // Send to TotalGuests
    }

    // Count Attended events.
    public int GetAttendedBookingCount(Guest guest) =>
        guest.GuestBookings?.Count(booking => booking.IsAttending) ?? 0;
}
