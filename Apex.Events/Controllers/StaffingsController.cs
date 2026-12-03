using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Add :int as workaround for issue with read write
namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing staffings.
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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Staffing>>> GetStaffings()
    {
        return await _context.Staffings.ToListAsync();
    }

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
