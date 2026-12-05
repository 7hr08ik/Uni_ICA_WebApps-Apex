using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.GuestPages;

public class IndexModel : PageModel
{
    private readonly EventsDbContext _context;

    public IndexModel(EventsDbContext context)
    {
        _context = context;
    }

    public IList<Guest> Guests { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Guests = await _context.Guests.ToListAsync();
    }
}
