using Apex.Events.Data;
using Apex.Events.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Services;

/// <summary>
/// Service for event rules and data access: the venue-reservation flows,
/// edit rules, soft/hard-delete cleanup, and the shared upcoming-events query.
/// Page models call into this service instead of holding the rules themselves.
/// </summary>
public class EventService
{
    private readonly EventsDbContext _context;
    private readonly VenuesService _venuesService;

    private static readonly DateTime DateSearchStart = DateTime.Today;
    private static readonly DateTime DateSearchEnd = DateTime.Today.AddMonths(24);

    public EventService(EventsDbContext context, VenuesService venuesService)
    {
        _context = context;
        _venuesService = venuesService;
    }

    // Create a new event
    public async Task<CreateEventResult> CreateEvent(Event newEvent)
    {
        var reservationFailed = false;

        // Attempt to reserve the venue via the Venues API.
        if (!string.IsNullOrWhiteSpace(newEvent.VenueCode) && newEvent.EventDate != default)
        {
            // Venues stores availability with a time
            var reference = await ReserveVenue(
                newEvent.EventTypeId, newEvent.EventDate, newEvent.VenueCode, windowDays: 14, earliestFirst: true);

            // Sanity check
            if (reference is not null)
            {
                newEvent.ReservationReference = reference;
            }
            else
            {
                reservationFailed = true;
            }
        }

        // Create
        _context.Events.Add(newEvent);
        await _context.SaveChangesAsync();

        // Return result
        return new CreateEventResult { SavedEvent = newEvent, ReservationFailed = reservationFailed };
    }

    // Update an event
    public async Task<EventEditOutcome> UpdateEvent(Event updated)
    {
        var existing = await _context.Events.FirstOrDefaultAsync(m => m.EventId == updated.EventId);

        // Sanity checks:
        if (existing is null)
        {
            return EventEditOutcome.EventNotFound;
        }

        // Date and type can't be changed once an event exists, so keep what's already stored.
        updated.EventDate = existing.EventDate;
        updated.EventTypeId = existing.EventTypeId;

        // Compare old and new details
        var venueChanged = existing.VenueCode != updated.VenueCode
                           || existing.EventDate != updated.EventDate;

        // If comparison is true
        if (venueChanged)
        {
            // Free the old reservation, then create a new one for the new venue.
            await RemoveReservation(existing.ReservationReference);

            if (!string.IsNullOrWhiteSpace(updated.VenueCode) && updated.EventDate != default)
            {
                // Silent null on failure: the event simply ends up without a reference.
                updated.ReservationReference = await ReserveVenue(
                    updated.EventTypeId, updated.EventDate, updated.VenueCode, windowDays: 14, earliestFirst: false);
            }
            else
            {
                updated.ReservationReference = null;
            }
        }
        else
        {
            updated.ReservationReference = existing.ReservationReference;
        }

        // Copy the input values onto the tracked ones
        existing.Title = updated.Title;
        existing.VenueCode = updated.VenueCode;
        existing.IsCancelled = updated.IsCancelled;
        existing.ReservationReference = updated.ReservationReference;

        // Attempt save
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EventExists(updated.EventId))
            {
                return EventEditOutcome.EventNotFound;
            }
            throw;
        }

        return EventEditOutcome.Saved;
    }

    // List upcoming events
    public async Task<List<Event>> GetUpcomingEvents()
    {
        return await _context.Events
            .Where(eventItem => eventItem.EventDate >= DateTime.Today && !eventItem.IsCancelled)
            .OrderBy(eventItem => eventItem.EventDate)
            .ToListAsync();
    }

    // List events with bookings
    public async Task<List<Event>> GetAllEventsWithBookingsAsync()
    {
        return await _context.Events
            .Include(eventItem => eventItem.GuestBookings)
            .Include(eventItem => eventItem.Staffings!)
                .ThenInclude(staffing => staffing.Staff)
            .ToListAsync();
    }

    // Show specific event
    public async Task<Event?> GetEventById(int eventid)
    {
        return await _context.Events.FirstOrDefaultAsync(m => m.EventId == eventid);
    }

    // Show a venues availability
    public async Task<List<AvailabilityDto>> GetVenueAvailability(string eventType)
    {
        return await _venuesService.GetAvailabilityAsync(eventType, DateSearchStart, DateSearchEnd) ?? new();
    }

    // List guests booked for an event
    public async Task<List<GuestBooking>> GetEventGuests(int eventid)
    {
        return await _context.GuestBookings
            .Include(b => b.Guest)
            .Where(b => b.EventId == eventid)
            .OrderBy(b => b.Guest!.LastName)
            .ThenBy(b => b.Guest!.FirstName)
            .ToListAsync();
    }

    // List staff assigned to an event
    public async Task<List<Staffing>> GetEventStaffing(int eventid)
    {
        return await _context.Staffings
            .Include(s => s.Staff)
            .Where(s => s.EventId == eventid)
            .ToListAsync();
    }

    // Reserve venue for event
    private async Task<string?> ReserveVenue(
        string eventType, DateTime eventDate, string venueCode, int windowDays, bool earliestFirst)
    {
        var availability = await _venuesService.GetAvailabilityAsync(eventType, eventDate, eventDate.AddDays(windowDays));
        var candidates = availability?.Where(a => a.Code.Trim() == venueCode && a.Date.Date == eventDate.Date);
        var match = earliestFirst
            ? candidates?.OrderBy(a => a.Date).FirstOrDefault()
            : candidates?.FirstOrDefault();
        var availabilityDate = match?.Date ?? eventDate;

        var reservation = await _venuesService.CreateReservationAsync(new ReservationPostDto
        {
            EventDate = availabilityDate,
            VenueCode = venueCode
        });

        return reservation?.Reference;
    }

    // Soft Delete (Remove reservation, but keep details)
    public async Task<bool> SoftDeleteEvent(int eventid)
    {
        var ev = await _context.Events.FindAsync(eventid);
        if (ev == null)
        {
            return false;
        }

        // Free the venue reservation via Venues.
        await RemoveReservation(ev.ReservationReference);

        // Soft delete: keep the row, mark it cancelled.
        ev.IsCancelled = true;

        // Remove the staff as well. Take them off the cancelled event.
        var staffingsToRemove = await _context.Staffings
            .Where(staffing => staffing.EventId == ev.EventId)
            .ToListAsync();
        _context.Staffings.RemoveRange(staffingsToRemove);

        await _context.SaveChangesAsync();
        return true;
    }

    // Hard delete (Actually remove event data from the DB)
    public async Task<bool> HardDeleteEvent(int eventid)
    {
        var ev = await _context.Events.FindAsync(eventid);
        if (ev == null)
        {
            return false;
        }

        // Free the venue reservation via the Venues API.
        await RemoveReservation(ev.ReservationReference);

        _context.Events.Remove(ev);
        await _context.SaveChangesAsync();
        return true;
    }

    // Helper functions: Remove reservation from Venues
    private async Task RemoveReservation(string? reservationReference)
    {
        if (!string.IsNullOrWhiteSpace(reservationReference))
        {
            await _venuesService.DeleteReservationAsync(reservationReference);
        }
    }

    // Helper function
    private bool EventExists(int eventid)
    {
        return _context.Events.Any(e => e.EventId == eventid);
    }
}

// Return result of user actions
public class CreateEventResult
{
    public required Event SavedEvent { get; init; }
    public bool ReservationFailed { get; init; }
}

// Return result of event edit
public enum EventEditOutcome
{
    Saved,
    EventNotFound
}