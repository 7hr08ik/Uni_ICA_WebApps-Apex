using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// Add :int as workaround for issue with read write
namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing staff records.
/// </summary>
/// <remarks>Supports retrieving, creating, updating, and deleting staff records.</remarks>
[Route("api/[controller]")]
[ApiController]
public class StaffController : ControllerBase
{
    private readonly EventsDbContext _context;

    public StaffController(EventsDbContext context)
    {
        _context = context;// DI system injects TrainersDbContext (context) 
                           //    is copied to a local variable
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Staff>>> GetStaff()
    {
        return await _context.Staff.ToListAsync();
    }
    [HttpGet("{staffId:int}")]
    public async Task<ActionResult<Staff>> GetStaff(int staffId)
    {
        var staff = await _context.Staff.FindAsync(staffId);

        if (staff == null)
        {
            return NotFound();
        }

        return staff;
    }

    [HttpPut("{staffId:int}")]
    public async Task<IActionResult> PutStaff(int staffId, Staff staff)
    {
        if (staffId != staff.StaffId)
        {
            return BadRequest();
        }

        _context.Entry(staff).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StaffExists(staffId))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<Staff>> PostStaff(Staff staff)
    {
        _context.Staff.Add(staff);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStaff), new { id = staff.StaffId }, staff);
    }


    [HttpDelete("{staffId:int}")]
    public async Task<IActionResult> DeleteStaff(int staffId)
    {
        var staff = await _context.Staff.FindAsync(staffId);
        if (staff == null)
        {
            return NotFound();
        }

        _context.Staff.Remove(staff);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool StaffExists(int staffId)
    {
        return _context.Staff.Any(e => e.StaffId == staffId);
    }
}
