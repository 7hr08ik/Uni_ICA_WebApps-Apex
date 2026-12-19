using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.StaffPages;

/// <summary>
/// Provides the page model for booking staff onto an upcoming event.
/// </summary>
public class BookModel : PageModel
{
    private readonly EventsDbContext _context;

    public BookModel(EventsDbContext context)
    {
        _context = context;
    }

    // Create variables
    [BindProperty(SupportsGet = true)]
    public int? SelectedEventId { get; set; }
    [BindProperty]
    public List<int> SelectedStaffIds { get; set; } = new();
    public List<Event> UpcomingEvents { get; set; } = new();
    public List<Staff> EligibleStaff { get; set; } = new();

    public Event? SelectedEvent => UpcomingEvents.FirstOrDefault(eventItem => eventItem.EventId == SelectedEventId);

    // Main page loop
    public async Task OnGetAsync()
    {
        // Fetch the upcoming events and the eligible staff for the chosen event.
        await GetData();

        // Sanity Check: the chosen event must still be upcoming and active.
        if (SelectedEventId.HasValue && SelectedEvent == null)
        {
            ModelState.AddModelError(nameof(SelectedEventId), "Select an upcoming, active event.");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Sanity Check: an upcoming, active event must be chosen.
        if (!SelectedEventId.HasValue)
        {
            ModelState.AddModelError(nameof(SelectedEventId), "Select an upcoming, active event.");
            await GetData();
            return Page();
        }

        var eventId = SelectedEventId.Value;
        // Check that the selected staff members actually exist.
        var selectedStaffIds = SelectedStaffIds.Distinct().ToList();
        // Filter out any staff already assigned to this event.
        var alreadyAssignedStaffIds = await _context.Staffings
            .Where(staffing => staffing.EventId == eventId && selectedStaffIds.Contains(staffing.StaffId))
            .Select(staffing => staffing.StaffId)
            .ToListAsync();
        var staffIdsToBook = selectedStaffIds.Except(alreadyAssignedStaffIds).ToList();

        // Sanity Check: at least one staff member must be ticked.
        if (SelectedStaffIds.Count == 0)
        {
            ModelState.AddModelError(nameof(SelectedStaffIds), "Select at least one staff member to book.");
            await GetData();
            return Page();
        }

        // Book the remaining staff. The unique (EventId, StaffId) key can still be hit
        // if someone assigns the same staff member at the same moment, so catch that race.
        if (staffIdsToBook.Count > 0)
        {
            _context.Staffings.AddRange(staffIdsToBook.Select(staffId => new Staffing
            {
                EventId = eventId,
                StaffId = staffId
            }));

            await _context.SaveChangesAsync();
        }

        return RedirectToPage("/EventPages/Details", new { eventid = eventId });
    }

    // Fetch the upcoming events, then the staff not yet assigned to the chosen event
    // and not marked as unavailable.
    private async Task GetData()
    {
        UpcomingEvents = await _context.Events
            .AsNoTracking()
            .Where(eventItem => eventItem.EventDate >= DateTime.Today && !eventItem.IsCancelled)
            .OrderBy(eventItem => eventItem.EventDate)
            .ToListAsync();

        var selectedEvent = SelectedEvent;
        if (selectedEvent == null)
        {
            return;
        }

        EligibleStaff = await _context.Staff
            .AsNoTracking()
            .Where(staff => !staff.IsUnavailable && !_context.Staffings.Any(staffing =>
                staffing.EventId == selectedEvent.EventId && staffing.StaffId == staff.StaffId))
            .OrderBy(staff => staff.Role)
            .ThenBy(staff => staff.LastName)
            .ThenBy(staff => staff.FirstName)
            .ToListAsync();
    }
}