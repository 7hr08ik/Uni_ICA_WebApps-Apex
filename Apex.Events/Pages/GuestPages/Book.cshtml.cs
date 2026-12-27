using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.GuestPages;

/// <summary>
/// Provides the page model for booking guests onto an upcoming event.
/// </summary>
public class BookModel : PageModel
{
    private readonly EventService _eventService;
    private readonly GuestService _guestService;

    public BookModel(EventService eventService, GuestService guestService)
    {
        _eventService = eventService;
        _guestService = guestService;
    }

    // Create variables
    [BindProperty(SupportsGet = true)]
    public int? SelectedEventId { get; set; }

    [BindProperty]
    public List<int> SelectedGuestIds { get; set; } = new();

    public IList<Event> UpcomingEvents { get; set; } = default!;

    public IList<Guest> EligibleGuests { get; set; } = default!;

    // The event the user picked, from the upcoming list.
    public Event? SelectedEvent => UpcomingEvents.FirstOrDefault(e => e.EventId == SelectedEventId);

    public async Task OnGetAsync()
    {
        // Fetch the upcoming events and the eligible guests for the chosen event.
        await GetData();

        // Sanity check: the chosen event must still be upcoming and active.
        if (SelectedEventId.HasValue && SelectedEvent is null)
        {
            ModelState.AddModelError(nameof(SelectedEventId), "Select an upcoming, active event.");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Variables
        var eventId = SelectedEventId.Value;

        // The service books the selected guests onto the event, filtering out anyone already
        // booked for it (the dedupe rule), and reports whether nothing was ticked.
        var result = await _guestService.BookGuests(eventId, SelectedGuestIds);
        if (result.NoneSelected)
        {
            ModelState.AddModelError(nameof(SelectedGuestIds), "Select at least one guest to book.");
            await GetData();
            return Page();
        }

        // Hand over to the staff attendance page for this event.
        return RedirectToPage("/StaffPages/Book", new { SelectedEventId = eventId });
    }

    // Helper function
    // Fetch the upcoming events, then the guests not yet booked for the chosen event.
    private async Task GetData()
    {
        // Upcoming, active events to book onto.
        UpcomingEvents = await _eventService.GetUpcomingEvents();

        var selectedEvent = SelectedEvent;
        if (selectedEvent is null)
        {
            return;
        }

        // Guests not already booked for the selected event.
        EligibleGuests = await _guestService.GetEligibleGuests(selectedEvent.EventId);
    }
}