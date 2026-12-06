using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.VenuePages;

public class DeleteModel : PageModel
{
    private readonly VenuesDbContext _context;

    public DeleteModel(VenuesDbContext context)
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
        else
        {
            Venue = venue;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? code)
    {
        if (code is null)
        {
            return NotFound();
        }

        var venue = await _context.Venues.FindAsync(code);
        if (venue != null)
        {
            Venue = venue;
            _context.Venues.Remove(Venue);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
