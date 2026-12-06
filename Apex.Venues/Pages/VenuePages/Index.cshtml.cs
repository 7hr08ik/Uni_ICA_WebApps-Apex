using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.VenuePages;

public class IndexModel : PageModel
{
    private readonly VenuesDbContext _context;

    public IndexModel(VenuesDbContext context)
    {
        _context = context;
    }

    public IList<Venue> Venues { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Venues = await _context.Venues.ToListAsync();
    }
}
