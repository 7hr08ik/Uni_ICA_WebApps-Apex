using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.EventTypePages;

public class IndexModel : PageModel
{
    private readonly VenuesDbContext _context;

    public IndexModel(VenuesDbContext context)
    {
        _context = context;
    }

    public IList<EventType> EventTypes { get; set; } = default!;

    public async Task OnGetAsync()
    {
        EventTypes = await _context.EventTypes.ToListAsync();
    }
}
