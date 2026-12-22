using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.GuestPages;

/// <summary>
/// Provides the page model for booking guests onto an upcoming event.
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
    public List<int> SelectedGuestIds { get; set; } = new();
    public List<Event> UpcomingEvents { get; set; } = new();
    public List<Guest> EligibleGuests { get; set; } = new();

    public Event? SelectedEvent => UpcomingEvents.FirstOrDefault(eventItem => eventItem.EventId == SelectedEventId);

    // Main page loop
    public async Task OnGetAsync()
    {
        // Fetch the upcoming events and the eligible guests for the chosen event.
        await GetData();

        // Sanity Check: the chosen event must still be upcoming and active.
        if (SelectedEventId.HasValue && SelectedEvent == null)
        {
            ModelState.AddModelError(nameof(SelectedEventId), "Select an upcoming, active event.");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Variables
        var eventId = SelectedEventId.Value;
        var selectedGuestIds = SelectedGuestIds.ToList();
        var alreadyBookedGuestIds = await _context.GuestBookings // Filter out any guests already booked for this event.
            .Where(booking => booking.EventId == eventId && selectedGuestIds.Contains(booking.GuestId))
            .Select(booking => booking.GuestId)
            .ToListAsync();
        var guestIdsToBook = selectedGuestIds.Except(alreadyBookedGuestIds).ToList();

        // Sanity Check: at least one guest must be ticked.
        if (SelectedGuestIds.Count == 0)
        {
            ModelState.AddModelError(nameof(SelectedGuestIds), "Select at least one guest to book.");
            await GetData();
            return Page();
        }

        // Book the selected guests.
        if (guestIdsToBook.Count > 0)
        {
            _context.GuestBookings.AddRange(guestIdsToBook.Select(guestId => new GuestBooking
            {
                EventId = eventId,
                GuestId = guestId,
                IsAttending = false
            }));
            await _context.SaveChangesAsync();
        }

        // After guests are booked go straight to staff booking.
        return RedirectToPage("/StaffPages/Book", new { SelectedEventId = eventId });
    }

    // Helper function
    // Fetch the upcoming events, then the guests not yet booked for the chosen event.
    private async Task GetData()
    {
        UpcomingEvents = await _context.Events
            .AsNoTracking()
            .Where(eventItem => eventItem.EventDate >= DateTime.Today && !eventItem.IsCancelled)
            .OrderBy(eventItem => eventItem.EventDate)
            .ToListAsync();

        var selectedEvent = SelectedEvent;

        // Add check to fix warning on line 99
        if (selectedEvent == null)
        {
            return;
        }

        EligibleGuests = await _context.Guests
            .AsNoTracking()
            .Where(guest => !_context.GuestBookings.Any(booking =>
                booking.EventId == selectedEvent.EventId && booking.GuestId == guest.GuestId))
            .OrderBy(guest => guest.LastName)
            .ThenBy(guest => guest.FirstName)
            .ToListAsync();
    }
}