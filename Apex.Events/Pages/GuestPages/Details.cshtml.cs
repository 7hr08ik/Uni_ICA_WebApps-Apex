using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.GuestPages;

public class DetailsModel : PageModel
{
    private readonly EventsDbContext _context;

    public DetailsModel(EventsDbContext context)
    {
        _context = context;
    }

    public Guest Guest { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? guestid)
    {
        // List guest's bookings and the events
        var guest = await _context.Guests
            .Include(g => g.GuestBookings)
            .ThenInclude(b => b.Event)
            .FirstOrDefaultAsync(m => m.GuestId == guestid); // Copilot fixed an error by adding FirstOrDefaultAsync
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
