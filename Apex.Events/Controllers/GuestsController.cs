using Apex.Events.Data;
using Apex.Events.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing guests.
/// Added :int as workaround for issue with read write
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class GuestsController : ControllerBase
{
    private readonly EventsDbContext _context;

    public GuestsController(EventsDbContext context)
    {
        _context = context;// DI system injects EventsDbContext (context)
                           //    is copied to a local variable
    }

    // GET: Full list of all guests from api/Guests
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestDto>>> GetGuests()
    {
        // Map entities to DTOs
        var guests = await _context.Guests
            .Include(g => g.GuestBookings)
            .ToListAsync();

        return Ok(guests.Select(g => new GuestDto
        {
            GuestId = g.GuestId,
            FirstName = g.FirstName,
            LastName = g.LastName,
            Email = g.Email,
            Phone = g.Phone,
            IsAnonymised = g.IsAnonymised,
            Bookings = g.GuestBookings?.Select(b => new GuestBookingDto
            {
                EventId = b.EventId,
                GuestId = b.GuestId,
                IsAttending = b.IsAttending
            }).ToList() ?? new()
        }));
    }

    // GET: Get a specific guest by ID from api/Guests/5
    [HttpGet("{guestId:int}")]
    public async Task<ActionResult<GuestDto>> GetGuest(int guestId)
    {
        var guest = await _context.Guests
            .Include(g => g.GuestBookings)
            .FirstOrDefaultAsync(g => g.GuestId == guestId);

        if (guest == null)
        {
            return NotFound();
        }

        // Map entity to DTO
        return new GuestDto
        {
            GuestId = guest.GuestId,
            FirstName = guest.FirstName,
            LastName = guest.LastName,
            Email = guest.Email,
            Phone = guest.Phone,
            IsAnonymised = guest.IsAnonymised,
            Bookings = guest.GuestBookings?.Select(b => new GuestBookingDto
            {
                EventId = b.EventId,
                GuestId = b.GuestId,
                IsAttending = b.IsAttending
            }).ToList() ?? new()
        };
    }

    // PUT: Update a specific guest by ID from api/Guests/5
    [HttpPut("{guestId:int}")]
    public async Task<IActionResult> PutGuest(int guestId, Guest guest)
    {
        if (guestId != guest.GuestId)
        {
            return BadRequest();
        }

        _context.Entry(guest).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GuestExists(guestId))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // POST: Create a new guest from api/Guests
    [HttpPost]
    public async Task<ActionResult<GuestDto>> PostGuest(Guest guest)
    {
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGuest), new { guestId = guest.GuestId }, new GuestDto
        {
            GuestId = guest.GuestId,
            FirstName = guest.FirstName,
            LastName = guest.LastName,
            Email = guest.Email,
            Phone = guest.Phone,
            IsAnonymised = guest.IsAnonymised
        });
    }

    // DELETE: Soft delete a specific guest by ID from api/Guests/5
    [HttpDelete("{guestId:int}")]
    public async Task<IActionResult> DeleteGuest(int guestId)
    {
        var guest = await _context.Guests.FindAsync(guestId);
        if (guest == null)
        {
            return NotFound();
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GuestExists(int guestId)
    {
        return _context.Guests.Any(e => e.GuestId == guestId);
    }
}
