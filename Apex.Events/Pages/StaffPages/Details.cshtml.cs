using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.StaffPages;

public class DetailsModel : PageModel
{
    private readonly EventsDbContext _context;
    public DetailsModel(EventsDbContext context)
    {
        _context = context;
    }

    public Staff Staff { get; set; } = default!;

    // The events this staff member is still booked onto (future and not cancelled), soonest first.
    public List<Staffing> UpcomingAssignments { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? staffid)
    {
        if (staffid is null)
        {
            return NotFound();
        }

        // Bring in each staffing row and the event behind it, so we can show what's coming up.
        var staff = await _context.Staff
            .Include(s => s.Staffings)
                .ThenInclude(st => st.Event)
            .FirstOrDefaultAsync(m => m.StaffId == staffid);
        if (staff is null)
        {
            return NotFound();
        }
        else
        {
            Staff = staff;
        }

        // Keep just the assignments that are still to come — a future date and not cancelled.
        UpcomingAssignments = Staff.Staffings
            .Where(st => st.Event != null && st.Event.EventDate >= DateTime.Today && !st.Event.IsCancelled)
            .OrderBy(st => st.Event!.EventDate)
            .ToList();

        return Page();
    }
}
