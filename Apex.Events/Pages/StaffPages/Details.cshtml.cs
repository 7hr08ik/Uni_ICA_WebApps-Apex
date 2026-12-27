using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.StaffPages;

public class DetailsModel : PageModel
{
    private readonly StaffService _staffService;

    public DetailsModel(StaffService staffService)
    {
        _staffService = staffService;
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
        var staff = await _staffService.GetStaffAssignments(staffid.Value);
        if (staff is null)
        {
            return NotFound();
        }
        else
        {
            Staff = staff;
        }

        UpcomingAssignments = Staff.Staffings
            .Where(st => st.Event != null && st.Event.EventDate >= DateTime.Today && !st.Event.IsCancelled)
            .OrderBy(st => st.Event!.EventDate)
            .ToList();

        return Page();
    }
}