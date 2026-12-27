using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.StaffPages;

/// <summary>
/// Provides the page model for booking staff onto an upcoming event.
/// </summary>
public class BookModel : PageModel
{
    private readonly EventService _eventService;
    private readonly StaffService _staffService;

    public BookModel(EventService eventService, StaffService staffService)
    {
        _eventService = eventService;
        _staffService = staffService;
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

        // The service de-duplicates the selection, filters out any staff already assigned to
        // this event and books the rest
        var result = await _staffService.AssignStaff(eventId, SelectedStaffIds);
        if (result.NoneSelected)
        {
            // Sanity Check: at least one staff member must be ticked.
            ModelState.AddModelError(nameof(SelectedStaffIds), "Select at least one staff member to book.");
            await GetData();
            return Page();
        }

        return RedirectToPage("/EventPages/Details", new { eventid = eventId });
    }

    // Fetch the upcoming events, then the staff not yet assigned to the chosen event
    // and not marked as unavailable.
    private async Task GetData()
    {
        UpcomingEvents = await _eventService.GetUpcomingEvents();

        var selectedEvent = SelectedEvent;
        if (selectedEvent == null)
        {
            return;
        }

        EligibleStaff = await _staffService.GetEligibleStaff(selectedEvent.EventId);
    }
}