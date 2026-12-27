using Apex.Events.Data;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Services;

/// <summary>
/// Service for business rules and data access: eligible-staff selection, assignment
/// deduplication, assignment removal, and the staff reads and CRUD. Page models call into
/// this service instead of holding the rules themselves.
/// </summary>
public class StaffService
{
    private readonly EventsDbContext _context;

    public StaffService(EventsDbContext context)
    {
        _context = context;
    }

    // Create a new staff member
    public async Task CreateStaff(Staff staff)
    {
        _context.Staff.Add(staff);
        await _context.SaveChangesAsync();
    }

    // Update a staff member
    public async Task<StaffEditOutcome> UpdateStaff(Staff staff)
    {
        _context.Attach(staff).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StaffExists(staff.StaffId))
            {
                return StaffEditOutcome.StaffNotFound;
            }
            throw;
        }

        return StaffEditOutcome.Saved;
    }

    // List all staff
    public async Task<List<Staff>> GetAllStaff()
    {
        return await _context.Staff.ToListAsync();
    }

    // List all staff eligible for booking onto an event, not marked unavailable and not already assigned
    public async Task<List<Staff>> GetEligibleStaff(int eventId)
    {
        return await _context.Staff
            .Where(staff => !staff.IsUnavailable && !_context.Staffings.Any(staffing =>
                staffing.EventId == eventId && staffing.StaffId == staff.StaffId))
            .OrderBy(staff => staff.Role)
            .ThenBy(staff => staff.LastName)
            .ThenBy(staff => staff.FirstName)
            .ToListAsync();
    }

    // Show specific staff member
    public async Task<Staff?> GetStaffById(int staffid)
    {
        return await _context.Staff.FirstOrDefaultAsync(m => m.StaffId == staffid);
    }

    // Show a staff members assigned events
    public async Task<Staff?> GetStaffAssignments(int staffid)
    {
        return await _context.Staff
            .Include(s => s.Staffings)
            .ThenInclude(st => st.Event)
            .FirstOrDefaultAsync(m => m.StaffId == staffid);
    }

    // Assign the selected staff to an event. Sanity checks and filters
    public async Task<StaffBookingResult> AssignStaff(int eventId, List<int> selectedStaffIds)
    {
        // Sanity check: only distinct staff IDs should be processed.
        var distinctStaffIds = selectedStaffIds.Distinct().ToList();

        // Filter out any staff already assigned to this event.
        var alreadyAssignedStaffIds = await _context.Staffings
            .Where(staffing => staffing.EventId == eventId && distinctStaffIds.Contains(staffing.StaffId))
            .Select(staffing => staffing.StaffId)
            .ToListAsync();
        var staffIdsToBook = distinctStaffIds.Except(alreadyAssignedStaffIds).ToList();

        // Book the remaining staff.
        if (staffIdsToBook.Count > 0)
        {
            _context.Staffings.AddRange(staffIdsToBook.Select(staffId => new Staffing
            {
                EventId = eventId,
                StaffId = staffId
            }));

            await _context.SaveChangesAsync();
        }

        // Return the result of the booking operation.
        return new StaffBookingResult
        {
            NoneSelected = selectedStaffIds.Count == 0,
            BookedCount = staffIdsToBook.Count
        };
    }

    // Takes a staff member off an event by removing their staffing row
    public async Task RemoveAssignment(int eventid, int staffid)
    {
        // Find the staffing row for this event and this staff member.
        var staffing = await _context.Staffings
            .FirstOrDefaultAsync(s => s.EventId == eventid && s.StaffId == staffid);

        // Remove the row and save, then go back to the event so the list refreshes.
        _context.Staffings.Remove(staffing);
        await _context.SaveChangesAsync();
    }

    // Delete a staff member completely
    public async Task<bool> DeleteStaff(int staffid)
    {
        var staff = await _context.Staff.FindAsync(staffid);
        if (staff == null)
        {
            return false;
        }

        _context.Staff.Remove(staff);
        await _context.SaveChangesAsync();
        return true;
    }

    // Helper to check staff exist
    private bool StaffExists(int staffid)
    {
        return _context.Staff.Any(e => e.StaffId == staffid);
    }
}

// Return result of user actions
public class StaffBookingResult
{
    public bool NoneSelected { get; init; }
    public int BookedCount { get; init; }
}

// Return result of staff edit
public enum StaffEditOutcome
{
    Saved,
    StaffNotFound
}