using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.ReservationPages;

public class DetailsModel : PageModel
{
    private readonly VenuesDbContext _context;

    public DetailsModel(VenuesDbContext context)
    {
        _context = context;
    }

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
}
