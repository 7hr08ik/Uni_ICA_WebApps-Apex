using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Add :int as workaround for issue with read write
namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing events.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    private readonly EventsDbContext _context;

    public EventsController(EventsDbContext context)
    {
        _context = context;// DI system injects TrainersDbContext (context) 
                           //    is copied to a local variable
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
    {
        return await _context.Events.ToListAsync();
    }


    [HttpGet("{eventId:int}")]
    public async Task<ActionResult<Event>> GetEvent(int eventId)
    {
        var @event = await _context.Events.FindAsync(eventId);

        if (@event == null)
        {
            return NotFound();
        }

        return @event;
    }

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

    [HttpPost]
    public async Task<ActionResult<Event>> PostEvent(Event @event)
    {
        _context.Events.Add(@event);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvent), new { id = @event.EventId }, @event);
    }

    [HttpDelete("{eventId:int}")]
    public async Task<IActionResult> DeleteEvent(int eventId)
    {
        var @event = await _context.Events.FindAsync(eventId);
        if (@event == null)
        {
            return NotFound();
        }

        _context.Events.Remove(@event);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EventExists(int eventId)
    {
        return _context.Events.Any(e => e.EventId == eventId);
    }
}
