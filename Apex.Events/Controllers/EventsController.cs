using Apex.Events.Data;
using Apex.Events.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// 
namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing events.
/// Added :int as workaround for issue with read write
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    private readonly EventsDbContext _context;

    public EventsController(EventsDbContext context)
    {
        _context = context;// DI system injects EventsDbContext (context)
                           //    is copied to a local variable
    }

    // GET: Full list of all bookings from api/FoodBooking
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventDto>>> GetEvents()
    {
        // Map entities to summary DTOs with staff/guest counts
        var events = await _context.Events
            .Include(e => e.Staffings)
            .Include(e => e.GuestBookings)
            .ToListAsync();

        return Ok(events.Select(e => new EventDto
        {
            EventId = e.EventId,
            Title = e.Title,
            EventDate = e.EventDate,
            EventTypeId = e.EventTypeId,
            VenueCode = e.VenueCode,
            ReservationReference = e.ReservationReference,
            IsCancelled = e.IsCancelled,
            StaffCount = e.Staffings?.Count ?? 0,
            GuestCount = e.GuestBookings?.Count ?? 0
        }));
    }

    // GET: Get a specific event by ID from api/Events/5
    [HttpGet("{eventId:int}")]
    public async Task<ActionResult<EventDetailDto>> GetEvent(int eventId)
    {
        var @event = await _context.Events
            .Include(e => e.Staffings).ThenInclude(s => s.Staff)
            .Include(e => e.GuestBookings).ThenInclude(g => g.Guest)
            .FirstOrDefaultAsync(e => e.EventId == eventId);

        if (@event == null)
        {
            return NotFound();
        }

        // Map entity to detail DTO with staff and guest lists
        return new EventDetailDto
        {
            EventId = @event.EventId,
            Title = @event.Title,
            EventDate = @event.EventDate,
            EventTypeId = @event.EventTypeId,
            VenueCode = @event.VenueCode,
            ReservationReference = @event.ReservationReference,
            IsCancelled = @event.IsCancelled,
            Staff = @event.Staffings?.Select(s => new StaffDto
            {
                StaffId = s.Staff?.StaffId ?? 0,
                FirstName = s.Staff?.FirstName ?? string.Empty,
                LastName = s.Staff?.LastName ?? string.Empty,
                Email = s.Staff?.Email,
                Phone = s.Staff?.Phone,
                Role = s.Staff?.Role ?? string.Empty,
                IsFirstAider = s.Staff?.IsFirstAider ?? false,
                IsUnavailable = s.Staff?.IsUnavailable ?? false
            }).ToList() ?? new(),
            Guests = @event.GuestBookings?.Select(g => new GuestDto
            {
                GuestId = g.Guest?.GuestId ?? 0,
                FirstName = g.Guest?.FirstName ?? string.Empty,
                LastName = g.Guest?.LastName ?? string.Empty,
                Email = g.Guest?.Email,
                Phone = g.Guest?.Phone,
                IsAnonymised = g.Guest?.IsAnonymised ?? false,
                Bookings = new List<GuestBookingDto>
                {
                    new GuestBookingDto
                    {
                        EventId = g.EventId,
                        GuestId = g.GuestId,
                        IsAttending = g.IsAttending
                    }
                }
            }).ToList() ?? new()
        };
    }

    // PUT: Update a specific event by ID from api/Events/5
    [HttpPut("{eventId:int}")]
    public async Task<IActionResult> PutEvent(int eventId, Event @event)
    {
        if (eventId != @event.EventId)
        {
            return BadRequest();
        }

        _context.Entry(@event).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EventExists(eventId))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // POST: Create a new event from api/Events
    [HttpPost]
    public async Task<ActionResult<EventDto>> PostEvent(Event @event)
    {
        _context.Events.Add(@event);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvent), new { eventId = @event.EventId }, new EventDto
        {
            EventId = @event.EventId,
            Title = @event.Title,
            EventDate = @event.EventDate,
            EventTypeId = @event.EventTypeId,
            VenueCode = @event.VenueCode,
            ReservationReference = @event.ReservationReference,
            IsCancelled = @event.IsCancelled,
            StaffCount = 0,
            GuestCount = 0
        });
    }

    //  DELETE: Soft delete a specific event by ID from api/Events/5
    [HttpDelete("{eventId:int}")]
    public async Task<IActionResult> DeleteEvent(int eventId)
    {
        var @event = await _context.Events.FindAsync(eventId);
        if (@event == null)
        {
            return NotFound();
        }

        // Soft delete: mark the event as cancelled instead of removing it,
        // freeing any associated venue and staff (spec SHOULD requirement)
        @event.IsCancelled = true;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EventExists(int eventId)
    {
        return _context.Events.Any(e => e.EventId == eventId);
    }
}
