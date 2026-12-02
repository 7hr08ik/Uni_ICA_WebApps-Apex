using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GuestBookingsController : ControllerBase
{
    private readonly EventsDbContext _context;

    public GuestBookingsController(EventsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestBooking>>> GetGuestBookings()
    {
        return await _context.GuestBookings.ToListAsync();
    }

    [HttpGet("{eventid:int}/{guestid:int}")]
    public async Task<ActionResult<GuestBooking>> GetGuestBooking(int eventId, int guestId)
    {
        var guestBooking = await _context.GuestBookings.FindAsync(new object[] { eventId, guestId });

        if (guestBooking == null)
        {
            return NotFound();
        }

        return guestBooking;
    }

    [HttpPut("{eventid:int}/{guestid:int}")]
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

    [HttpPost]
    public async Task<ActionResult<GuestBooking>> PostGuestBooking(GuestBooking guestBooking)
    {
        _context.GuestBookings.Add(guestBooking);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetGuestBooking),
            new { eventId = guestBooking.EventId, guestId = guestBooking.GuestId },
            guestBooking);
    }

    [HttpDelete("{eventid:int}/{guestId:int}")]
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
