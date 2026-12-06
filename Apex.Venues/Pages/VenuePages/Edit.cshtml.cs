using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.VenuePages;

public class EditModel : PageModel
{
    private readonly VenuesDbContext _context;

    public EditModel(VenuesDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Venue Venue { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(string? code)
    {
        if (code is null)
        {
            return NotFound();
        }

        var venue = await _context.Venues.FirstOrDefaultAsync(m => m.Code == code);
        if (venue is null)
        {
            return NotFound();
        }
        Venue = venue;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Venue).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!VenueExists(Venue.Code))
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

    private bool VenueExists(string code)
    {
        return _context.Venues.Any(e => e.Code == code);
    }
}
