using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.ReservationPages;

public class EditModel : PageModel
{
    private readonly VenuesDbContext _context;

    public EditModel(VenuesDbContext context)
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
        Reservation = r;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Reservation).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ReservationExists(Reservation.Reference))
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

    private bool ReservationExists(string reference)
    {
        return _context.Reservations.Any(e => e.Reference == reference);
    }
}
