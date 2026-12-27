using Apex.Events.Data;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Services;

/// <summary>
/// Service for guest rules and data access: the anonymising step single-sourced
/// for both guest post paths, eligible-guest selection, booking deduplication, attendance
/// registration, booking cancellation, and the guest reads and CRUD. Page models call into
/// this service instead of holding the rules themselves.
/// </summary>
public class GuestService
{
    private readonly EventsDbContext _context;

    public GuestService(EventsDbContext context)
    {
        _context = context;
    }

    // Create a new guest, with the anonymising step.
    public async Task CreateGuest(Guest guest)
    {
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        // Same anonymising step as Edit.
        if (guest.IsAnonymised)
        {
            ApplyAnonymisation(guest);
            await _context.SaveChangesAsync();
        }
    }

    // Update a guest.
    public async Task<GuestEditOutcome> UpdateGuest(Guest guest)
    {
        // If the "anonymise" box is ticked, strip the guest's personal details.
        if (guest.IsAnonymised)
        {
            ApplyAnonymisation(guest);
        }

        _context.Attach(guest).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GuestExists(guest.GuestId))
            {
                return GuestEditOutcome.GuestNotFound;
            }
            throw;
        }

        return GuestEditOutcome.Saved;
    }

    // List all guests with their bookings included
    public async Task<List<Guest>> GetAllGuests()
    {
        return await _context.Guests
            .Include(guest => guest.GuestBookings)
            .ToListAsync();
    }

    // List all guests eligible for booking into an event
    public async Task<List<Guest>> GetEligibleGuests(int eventId)
    {
        return await _context.Guests
            .Where(guest => !_context.GuestBookings.Any(booking =>
                booking.EventId == eventId && booking.GuestId == guest.GuestId))
            .OrderBy(guest => guest.LastName)
            .ThenBy(guest => guest.FirstName)
            .ToListAsync();
    }

    // Show specific Guest
    public async Task<Guest?> GetGuestById(int guestid)
    {
        return await _context.Guests.FirstOrDefaultAsync(m => m.GuestId == guestid);
    }

    // Show a guests booked events
    public async Task<Guest?> GetGuestBookings(int guestid)
    {
        return await _context.Guests
            .Include(g => g.GuestBookings)
            .ThenInclude(b => b.Event)
            .FirstOrDefaultAsync(m => m.GuestId == guestid); // Copilot fixed an error by adding FirstOrDefaultAsync
    }

    // Book the selected guest into an event.
    public async Task<GuestBookingResult> BookGuests(int eventId, List<int> selectedGuestIds)
    {
        // Filter out any guests already booked for this event.
        var alreadyBookedGuestIds = await _context.GuestBookings
            .Where(booking => booking.EventId == eventId && selectedGuestIds.Contains(booking.GuestId))
            .Select(booking => booking.GuestId)
            .ToListAsync();
        var guestIdsToBook = selectedGuestIds.Except(alreadyBookedGuestIds).ToList();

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

        // Return the result of the booking operation.
        return new GuestBookingResult
        {
            NoneSelected = selectedGuestIds.Count == 0,
            BookedCount = guestIdsToBook.Count
        };
    }

    // Register a guests confirmed attendance
    public async Task<GuestBookingOutcome> RegisterAttendance(int eventid, int guestid, bool isAttending)
    {
        var booking = await _context.GuestBookings
            .FirstOrDefaultAsync(b => b.EventId == eventid && b.GuestId == guestid);

        if (booking is null)
        {
            return GuestBookingOutcome.BookingNotFound;
        }

        booking.IsAttending = isAttending;
        await _context.SaveChangesAsync();

        return GuestBookingOutcome.Updated;
    }

    // Cancel a guests booking
    public async Task CancelBooking(int eventid, int guestid)
    {
        // Find the booking for this event and this guest — the two together pin down the row.
        var booking = await _context.GuestBookings
            .FirstOrDefaultAsync(b => b.EventId == eventid && b.GuestId == guestid);

        // Remove the booking and save, then go back to the event so the list refreshes.
        _context.GuestBookings.Remove(booking);
        await _context.SaveChangesAsync();
    }

    // Delete a guest from the DB
    public async Task<bool> DeleteGuestAsync(int guestid)
    {
        var guest = await _context.Guests.FindAsync(guestid);
        if (guest == null)
        {
            return false;
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();
        return true;
    }

    // Helper function to anonymize a guest.
    private static void ApplyAnonymisation(Guest guest)
    {
        guest.FirstName = "Anonymised";
        guest.LastName = $"Guest {guest.GuestId}";
        guest.Email = null;
        guest.Phone = null;
    }

    // Helper to check guest exists
    private bool GuestExists(int guestid)
    {
        return _context.Guests.Any(e => e.GuestId == guestid);
    }
}

// Return result of user actions
public class GuestBookingResult
{
    public bool NoneSelected { get; init; }
    public int BookedCount { get; init; }
}

// Return result of guest edit
public enum GuestEditOutcome
{
    Saved,
    GuestNotFound
}

// Return result of guest booking
public enum GuestBookingOutcome
{
    Updated,
    BookingNotFound
}