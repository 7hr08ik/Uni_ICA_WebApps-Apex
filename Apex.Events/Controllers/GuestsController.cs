using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Add :int as workaround for issue with read write
namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing guests.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class GuestsController : ControllerBase
{
    private readonly EventsDbContext _context;

    public GuestsController(EventsDbContext context)
    {
        _context = context;// DI system injects TrainersDbContext (context) 
                           //    is copied to a local variable
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Guest>>> GetGuests()
    {
        return await _context.Guests.ToListAsync();
    }

    [HttpGet("{guestId:int}")]
    public async Task<ActionResult<Guest>> GetGuest(int guestId)
    {
        var guest = await _context.Guests.FindAsync(guestId);

        if (guest == null)
        {
            return NotFound();
        }

        return guest;
    }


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

    [HttpPost]
    public async Task<ActionResult<Guest>> PostGuest(Guest guest)
    {
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGuest), new { id = guest.GuestId }, guest);
    }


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
