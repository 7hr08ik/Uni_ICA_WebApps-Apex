using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.ReservationPages;

public class DeleteModel : PageModel
{
    private readonly VenuesDbContext _context;

    public DeleteModel(VenuesDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Reservation Reservation { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(string? reference)
    {
        if (reference is null)
        {
            return NotFound();
        }

        var r = await _context.Reservations.FirstOrDefaultAsync(m => m.Reference == reference);
        if (r is null)
        {
            return NotFound();
        }
        else
        {
            Reservation = r;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? reference)
    {
        if (reference is null)
        {
            return NotFound();
        }

        var r = await _context.Reservations.FindAsync(reference);
        if (r != null)
        {
            Reservation = r;
            _context.Reservations.Remove(Reservation);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
