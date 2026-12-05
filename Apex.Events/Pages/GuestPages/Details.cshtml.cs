using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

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
        if (guestid is null)
        {
            return NotFound();
        }

        var guest = await _context.Guests.FirstOrDefaultAsync(m => m.GuestId == guestid);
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
