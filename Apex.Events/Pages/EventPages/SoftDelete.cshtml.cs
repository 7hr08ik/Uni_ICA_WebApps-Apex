using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.EventPages;

public class SoftDeleteModel : PageModel
{
    private readonly EventsDbContext _context;
    private readonly VenuesService _venuesService;

    public SoftDeleteModel(EventsDbContext context, VenuesService venuesService)
    {
        _context = context;
        _venuesService = venuesService;
    }

    [BindProperty]
    public Event Event { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? eventid)
    {
        if (eventid is null)
        {
            return NotFound();
        }

        var ev = await _context.Events.FirstOrDefaultAsync(m => m.EventId == eventid);
        if (ev is null)
        {
            return NotFound();
        }
        else
        {
            Event = ev;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? eventid)
    {
        if (eventid is null)
        {
            return NotFound();
        }

        var ev = await _context.Events.FindAsync(eventid);
        if (ev != null)
        {
            Event = ev;

            // Free the venue reservation via the Venues API.
            if (!string.IsNullOrWhiteSpace(ev.ReservationReference))
            {
                await _venuesService.DeleteReservationAsync(ev.ReservationReference);
            }

            // Soft delete: keep the row, mark it cancelled.
            ev.IsCancelled = true;

            // Remove the staff as well. Take them off the cancelled event.
            var staffingsToRemove = await _context.Staffings
                .Where(staffing => staffing.EventId == ev.EventId)
                .ToListAsync();
            _context.Staffings.RemoveRange(staffingsToRemove);

            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
