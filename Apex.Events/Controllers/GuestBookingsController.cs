using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing guest bookings.
/// Added :int as workaround for issue with read write
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class GuestBookingsController : ControllerBase
{
    private readonly EventsDbContext _context;

    public GuestBookingsController(EventsDbContext context)
    {
        _context = context;
    }

    /// GET: Full list of all guest bookings from api/GuestBookings
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestBooking>>> GetGuestBookings()
    {
        return await _context.GuestBookings.ToListAsync();
    }

    // GET: Get a specific guest booking by EventId and GuestId from api/GuestBookings/{eventId}/{guestId}
    [HttpGet("{eventId:int}/{guestId:int}")]
    public async Task<ActionResult<GuestBooking>> GetGuestBooking(int eventId, int guestId)
    {
        var guestBooking = await _context.GuestBookings.FindAsync(new object[] { eventId, guestId });

        if (guestBooking == null)
        {
            return NotFound();
        }

        return guestBooking;
    }

    // PUT: Update a specific guest booking by EventId and GuestId from api/GuestBookings/{eventId}/{guestId}
    [HttpPut("{eventId:int}/{guestId:int}")]
    public async Task<IActionResult> PutGuestBooking(int eventId, int guestId, GuestBooking guestBooking)
    {
        if (eventId != guestBooking.EventId || guestId != guestBooking.GuestId)
        {
            return BadRequest();
        }

        _context.Entry(guestBooking).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GuestBookingExists(eventId, guestId))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // POST: Create a new guest booking from api/GuestBookings
    [HttpPost]
    public async Task<ActionResult<GuestBooking>> PostGuestBooking(GuestBooking guestBooking)
    {
        // Validate that the Event and Guest exist before adding the booking
        if (!_context.Events.Any(e => e.EventId == guestBooking.EventId))
        {
            return BadRequest("Event not found.");
        }
        if (!_context.Guests.Any(g => g.GuestId == guestBooking.GuestId))
        {
            return BadRequest("Guest not found.");
        }

        _context.GuestBookings.Add(guestBooking);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetGuestBooking),
            new { eventId = guestBooking.EventId, guestId = guestBooking.GuestId },
            guestBooking);
    }

    // DELETE: Soft delete a specific guest booking by EventId and GuestId from api/GuestBookings/{eventId}/{guestId}
    [HttpDelete("{eventId:int}/{guestId:int}")]
    public async Task<IActionResult> DeleteGuestBooking(int eventId, int guestId)
    {
        var guestBooking = await _context.GuestBookings.FindAsync(new object[] { eventId, guestId });
        if (guestBooking == null)
        {
            return NotFound();
        }

        _context.GuestBookings.Remove(guestBooking);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GuestBookingExists(int eventId, int guestId)
    {
        return _context.GuestBookings.Any(e => e.EventId == eventId && e.GuestId == guestId);
    }
}
