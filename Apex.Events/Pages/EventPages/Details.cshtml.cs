using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.EventPages;

public class DetailsModel : PageModel
{
    private readonly EventService _eventService;
    private readonly GuestService _guestService;
    private readonly StaffService _staffService;
    private readonly VenuesService _venuesService;
    private readonly CateringService _cateringService;

    public DetailsModel(EventService eventService, GuestService guestService, StaffService staffService,
        VenuesService venuesService, CateringService cateringService)
    {
        _eventService = eventService;
        _guestService = guestService;
        _staffService = staffService;
        _venuesService = venuesService;
        _cateringService = cateringService;
    }

    public Event Event { get; set; } = default!;
    public Apex.Venues.Dtos.ReservationGetDto? Reservation { get; set; }
    public string? VenueError { get; set; }

    // Guests and staff assigned to this event (details include venue, staff and guests)
    public List<GuestBooking> GuestBookings { get; set; } = new();
    public List<Staffing> Staffings { get; set; } = new();
    public int AttendingCount => GuestBookings.Count(b => b.IsAttending);

    // Food bookings for this event, pulled from the Catering API (ClientReferenceId = EventId)
    public List<FoodBookingDto> FoodBookings { get; set; } = new();
    public Dictionary<int, string> MenuNames { get; set; } = new();
    public string? CateringError { get; set; }

    public async Task<IActionResult> OnGetAsync(int? eventid)
    {
        if (eventid is null)
        {
            return NotFound();
        }

        var ev = await _eventService.GetEventById(eventid.Value);
        if (ev is null)
        {
            return NotFound();
        }

        Event = ev;

        GuestBookings = await _eventService.GetEventGuests(eventid.Value);

        Staffings = await _eventService.GetEventStaffing(eventid.Value);

        if (!string.IsNullOrWhiteSpace(ev.ReservationReference))
        {
            Reservation = await _venuesService.GetReservationAsync(ev.ReservationReference);
            if (Reservation is null)
            {
                VenueError = "Could not load reservation details from the Venues API.";
            }
        }

        var bookings = await _cateringService.GetFoodBookingsAsync();
        var menus = await _cateringService.GetMenusAsync();
        if (bookings is null || menus is null)
        {
            CateringError = "Could not load food bookings from the Catering API. Is the Catering service running?";
        }
        else
        {
            MenuNames = menus.ToDictionary(m => m.MenuId, m => m.MenuName);
            FoodBookings = bookings.Where(b => b.ClientReferenceId == eventid).ToList();
        }

        return Page();
    }

    // Asked copilot for help creating a toggleable button.
    public async Task<IActionResult> OnPostMarkAttendanceAsync(int eventid, int guestid, bool isAttending)
    {
        // Bookings have no ID of their own, so the event + guest pair is used
        var outcome = await _guestService.RegisterAttendance(eventid, guestid, isAttending);
        if (outcome == GuestBookingOutcome.BookingNotFound)
        {
            return NotFound();
        }

        return RedirectToPage("./Details", new { eventid });
    }

    // Cancel a guest's booking by taking them off this event altogether.
    public async Task<IActionResult> OnPostRemoveGuestAsync(int eventid, int guestid)
    {
        // The service removes the booking; then go back to the event so the list refreshes.
        await _guestService.CancelBooking(eventid, guestid);

        return RedirectToPage("./Details", new { eventid });
    }

    // Take a staff member off this event by removing their staffing row.
    public async Task<IActionResult> OnPostRemoveStaffAsync(int eventid, int staffid)
    {
        // The service removes the staffing row; then go back to the event so the list refreshes.
        await _staffService.RemoveAssignment(eventid, staffid);

        return RedirectToPage("./Details", new { eventid });
    }
}