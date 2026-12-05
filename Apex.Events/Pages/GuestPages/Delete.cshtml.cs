using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.GuestPages;

public class DeleteModel : PageModel
{
    private readonly EventsDbContext _context;

    public DeleteModel(EventsDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? guestid)
    {
        if (guestid is null)
        {
            return NotFound();
        }

        var guest = await _context.Guests.FindAsync(guestid);
        if (guest != null)
        {
            Guest = guest;
            _context.Guests.Remove(Guest);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
