using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.GuestPages;

public class EditModel : PageModel
{
    private readonly EventsDbContext _context;

    public EditModel(EventsDbContext context)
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
        Guest = guest;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // If the "anonymise" box is ticked, strip the guest's personal details.
        if (Guest.IsAnonymised)
        {
            Guest.FirstName = "Anonymised";
            Guest.LastName = $"Guest {Guest.GuestId}";
            Guest.Email = null;
            Guest.Phone = null;
        }

        _context.Attach(Guest).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GuestExists(Guest.GuestId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool GuestExists(int guestid)
    {
        return _context.Guests.Any(e => e.GuestId == guestid);
    }
}
