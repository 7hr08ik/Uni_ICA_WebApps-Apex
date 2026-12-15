using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.EventPages;

public class IndexModel : PageModel
{
    private readonly EventsDbContext _context;

    public IndexModel(EventsDbContext context)
    {
        _context = context;
    }

    // Create a new list of all the Events
    public IList<Event> Events { get; set; } = default!;

    //Processes to run when loading the page.
    public async Task OnGetAsync()
    {
        // Calculate the number off guests attending.
        Events = await _context.Events
            .Include(eventItem => eventItem.GuestBookings)
            .Include(eventItem => eventItem.Staffings!)
                .ThenInclude(staffing => staffing.Staff)
            .ToListAsync();
    }
}
