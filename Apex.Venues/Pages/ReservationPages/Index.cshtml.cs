using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.ReservationPages;

public class IndexModel : PageModel
{
    private readonly VenuesDbContext _context;

    public IndexModel(VenuesDbContext context)
    {
        _context = context;
    }

    public IList<Reservation> Reservations { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Reservations = await _context.Reservations.ToListAsync();
    }
}
