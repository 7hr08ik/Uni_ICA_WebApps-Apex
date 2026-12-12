using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing staffings.
/// Added :int as workaround for issue with read write
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class StaffingsController : ControllerBase
{
    private readonly EventsDbContext _context;

    public StaffingsController(EventsDbContext context)
    {
        _context = context;// DI system injects TrainersDbContext (context) 
                           //    is copied to a local variable
    }

    // GET: Full list of all staffings from api/Staffings
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Staffing>>> GetStaffings()
    {
        return await _context.Staffings.ToListAsync();
    }

    // GET: Get a specific staffing by EventId and StaffId from api/Staffings/{eventId}/{staffId}
    [HttpGet("{eventId:int}/{staffId:int}")]
    public async Task<ActionResult<Staffing>> GetStaffing(int eventId, int staffId)
    {
        var staffing = await _context.Staffings.FindAsync(new object[] { eventId, staffId });

        if (staffing == null)
        {
            return NotFound();
        }

        return staffing;
    }

    // PUT: Update a specific staffing by EventId and StaffId from api/Staffings/{eventId}/{staffId}
    [HttpPut("{eventId:int}/{staffId:int}")]
    public async Task<IActionResult> PutStaffing(int eventId, int staffId, Staffing staffing)
    {
        if (eventId != staffing.EventId || staffId != staffing.StaffId)
        {
            return BadRequest();
        }

        _context.Entry(staffing).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StaffingExists(eventId, staffId))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // POST: Create a new staffing from api/Staffings
    [HttpPost]
    public async Task<ActionResult<Staffing>> PostStaffing(Staffing staffing)
    {
        // Validate that the Event and Staff exist before adding the assignment
        if (!_context.Events.Any(e => e.EventId == staffing.EventId))
        {
            return BadRequest("Event not found.");
        }
        if (!_context.Staff.Any(s => s.StaffId == staffing.StaffId))
        {
            return BadRequest("Staff not found.");
        }

        _context.Staffings.Add(staffing);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetStaffing),
            new { eventId = staffing.EventId, staffId = staffing.StaffId },
            staffing);
    }

    // DELETE: Soft delete a specific staffing by EventId and StaffId from api/Staffings/{eventId}/{staffId}
    [HttpDelete("{eventId:int}/{staffId:int}")]
    public async Task<IActionResult> DeleteStaffing(int eventId, int staffId)
    {
        var staffing = await _context.Staffings.FindAsync(new object[] { eventId, staffId });
        if (staffing == null)
        {
            return NotFound();
        }

        _context.Staffings.Remove(staffing);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool StaffingExists(int eventId, int staffId)
    {
        return _context.Staffings.Any(e => e.EventId == eventId && e.StaffId == staffId);
    }
}
