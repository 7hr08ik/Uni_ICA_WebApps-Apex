using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.EventPages;

public class DetailsModel : PageModel
{
    private readonly EventsDbContext _context;
    private readonly VenuesService _venuesService;
    private readonly CateringService _cateringService;

    public DetailsModel(EventsDbContext context, VenuesService venuesService, CateringService cateringService)
    {
        _context = context;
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

        var ev = await _context.Events.FirstOrDefaultAsync(m => m.EventId == eventid);
        if (ev is null)
        {
            return NotFound();
        }

        Event = ev;

        GuestBookings = await _context.GuestBookings
            .Include(b => b.Guest)
            .Where(b => b.EventId == eventid)
            .OrderBy(b => b.Guest!.LastName)
            .ThenBy(b => b.Guest!.FirstName)
            .ToListAsync();

        Staffings = await _context.Staffings
            .Include(s => s.Staff)
            .Where(s => s.EventId == eventid)
            .ToListAsync();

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
        // Bookings have no ID of their own, so the event + guest pair is what locates the row.
        // Looking it up by both keys also means this can only edit a booking that really exists.
        var booking = await _context.GuestBookings
            .FirstOrDefaultAsync(b => b.EventId == eventid && b.GuestId == guestid);

        if (booking is null)
        {
            return NotFound();
        }

        booking.IsAttending = isAttending;
        await _context.SaveChangesAsync();

        return RedirectToPage("./Details", new { eventid });
    }

    // Cancel a guest's booking by taking them off this event altogether.
    public async Task<IActionResult> OnPostRemoveGuestAsync(int eventid, int guestid)
    {
        // Find the booking for this event and this guest — the two together pin down the row.
        var booking = await _context.GuestBookings
            .FirstOrDefaultAsync(b => b.EventId == eventid && b.GuestId == guestid);

        // Remove the booking and save, then go back to the event so the list refreshes.
        _context.GuestBookings.Remove(booking);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Details", new { eventid });
    }

    // Take a staff member off this event by removing their staffing row.
    public async Task<IActionResult> OnPostRemoveStaffAsync(int eventid, int staffid)
    {
        // Find the staffing row for this event and this staff member.
        var staffing = await _context.Staffings
            .FirstOrDefaultAsync(s => s.EventId == eventid && s.StaffId == staffid);

        // Remove the row and save, then go back to the event so the list refreshes.
        _context.Staffings.Remove(staffing);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Details", new { eventid });
    }
}