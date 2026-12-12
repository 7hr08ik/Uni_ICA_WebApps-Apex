using Apex.Events.Data;
using Apex.Events.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Controllers;

/// <summary>
/// Provides API endpoints for managing staff records.
/// Added :int as workaround for issue with read write
/// </summary>
/// <remarks>Supports retrieving, creating, updating, and deleting staff records.</remarks>
[Route("api/[controller]")]
[ApiController]
public class StaffController : ControllerBase
{
    private readonly EventsDbContext _context;

    public StaffController(EventsDbContext context)
    {
        _context = context;// DI system injects EventsDbContext (context)
                           //    is copied to a local variable
    }

    // GET: Full list of all staff from api/Staff
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StaffDto>>> GetStaff()
    {
        // Map entities to DTOs
        var staff = await _context.Staff
            .Where(s => !s.IsUnavailable)
            .Include(s => s.Staffings).ThenInclude(st => st.Event)
            .ToListAsync();

        return Ok(staff.Select(s => new StaffDto
        {
            StaffId = s.StaffId,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Email = s.Email,
            Phone = s.Phone,
            Role = s.Role,
            IsFirstAider = s.IsFirstAider,
            IsUnavailable = s.IsUnavailable,
            UpcomingEvents = s.Staffings?.Where(st => st.Event != null && st.Event.EventDate >= DateTime.Today && !st.Event.IsCancelled)
                .Select(st => new EventDto
                {
                    EventId = st.Event!.EventId,
                    Title = st.Event.Title,
                    EventDate = st.Event.EventDate,
                    EventTypeId = st.Event.EventTypeId,
                    VenueCode = st.Event.VenueCode,
                    ReservationReference = st.Event.ReservationReference,
                    IsCancelled = st.Event.IsCancelled
                }).ToList() ?? new()
        }));
    }

    // GET: Get a specific staff member by ID from api/Staff/5
    [HttpGet("{staffId:int}")]
    public async Task<ActionResult<StaffDto>> GetStaff(int staffId)
    {
        var staff = await _context.Staff
            .Include(s => s.Staffings).ThenInclude(st => st.Event)
            .FirstOrDefaultAsync(s => s.StaffId == staffId && !s.IsUnavailable);

        if (staff == null)
        {
            return NotFound();
        }

        // Map entity to DTO
        return new StaffDto
        {
            StaffId = staff.StaffId,
            FirstName = staff.FirstName,
            LastName = staff.LastName,
            Email = staff.Email,
            Phone = staff.Phone,
            Role = staff.Role,
            IsFirstAider = staff.IsFirstAider,
            IsUnavailable = staff.IsUnavailable,
            UpcomingEvents = staff.Staffings?.Where(st => st.Event != null && st.Event.EventDate >= DateTime.Today && !st.Event.IsCancelled)
                .Select(st => new EventDto
                {
                    EventId = st.Event!.EventId,
                    Title = st.Event.Title,
                    EventDate = st.Event.EventDate,
                    EventTypeId = st.Event.EventTypeId,
                    VenueCode = st.Event.VenueCode,
                    ReservationReference = st.Event.ReservationReference,
                    IsCancelled = st.Event.IsCancelled
                }).ToList() ?? new()
        };
    }

    // PUT: Update a specific staff member by ID from api/Staff/5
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

    // POST: Create a new staff member from api/Staff
    [HttpPost]
    public async Task<ActionResult<StaffDto>> PostStaff(Staff staff)
    {
        _context.Staff.Add(staff);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStaff), new { staffId = staff.StaffId }, new StaffDto
        {
            StaffId = staff.StaffId,
            FirstName = staff.FirstName,
            LastName = staff.LastName,
            Email = staff.Email,
            Phone = staff.Phone,
            Role = staff.Role,
            IsFirstAider = staff.IsFirstAider,
            IsUnavailable = staff.IsUnavailable
        });
    }

    // DELETE: Soft delete a specific staff member by ID from api/Staff/5
    [HttpDelete("{staffId:int}")]
    public async Task<IActionResult> DeleteStaff(int staffId)
    {
        var staff = await _context.Staff.FindAsync(staffId);
        if (staff == null || staff.IsUnavailable)
        {
            return NotFound();
        }

        // Soft delete: mark the staff member as cancelled instead of removing them,
        // keeping their record (and staffing history) for HR purposes
        staff.IsUnavailable = true;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool StaffExists(int staffId)
    {
        return _context.Staff.Any(e => e.StaffId == staffId && !e.IsUnavailable);
    }
}
