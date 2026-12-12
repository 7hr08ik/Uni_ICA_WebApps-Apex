using Apex.Catering.Data;
using Apex.Catering.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



/// <summary>
/// Provides API endpoints for managing food bookings.
/// Added :int as workaround for issue with read write. 
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class FoodBookingsController : ControllerBase
{
    private readonly MenuDbContext _context;
    public FoodBookingsController(MenuDbContext context)
    {
        _context = context;
    }

    // GET: api/FoodBooking
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodBookingDto>>> GetFoodBooking()
    {
        // Map entities to DTOs
        var bookings = await _context.FoodBookings.ToListAsync();

        return Ok(bookings.Select(static b => new FoodBookingDto
        {
            FoodBookingId = b.FoodBookingId,
            ClientReferenceId = b.ClientReferenceId,
            NumberOfGuests = b.NumberOfGuests,
            MenuId = b.MenuId
        }));
    }

    // GET: api/FoodBooking/5
    [HttpGet("{foodbookingid:int}")]
    public async Task<ActionResult<FoodBookingDto>> GetFoodBooking(int foodbookingid)
    {
        var foodbooking = await _context.FoodBookings.FindAsync(foodbookingid);

        if (foodbooking == null)
        {
            return NotFound();
        }

        // Map entity to DTO
        return new FoodBookingDto
        {
            FoodBookingId = foodbooking.FoodBookingId,
            ClientReferenceId = foodbooking.ClientReferenceId,
            NumberOfGuests = foodbooking.NumberOfGuests,
            MenuId = foodbooking.MenuId
        };
    }

    // POST: api/FoodBooking
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FoodBookingDto>> PostFoodBooking(FoodBooking foodbooking)
    {
        _context.FoodBookings.Add(foodbooking);
        await _context.SaveChangesAsync();

        // Returns FoodBooking as confirmation
        return CreatedAtAction("GetFoodBooking", new { foodbookingid = foodbooking.FoodBookingId }, new FoodBookingDto
        {
            FoodBookingId = foodbooking.FoodBookingId,
            ClientReferenceId = foodbooking.ClientReferenceId,
            NumberOfGuests = foodbooking.NumberOfGuests,
            MenuId = foodbooking.MenuId
        });
    }

    // PUT: api/FoodBooking/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{foodbookingid:int}")]
    public async Task<IActionResult> PutFoodBooking(int? foodbookingid, FoodBooking foodbooking)
    {
        if (foodbookingid != foodbooking.FoodBookingId)
        {
            return BadRequest();
        }

        _context.Entry(foodbooking).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FoodBookingExists(foodbookingid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        // Returns FoodBooking as confirmation
        return CreatedAtAction("GetFoodBooking", new { foodbookingid = foodbooking.FoodBookingId }, new FoodBookingDto
        {
            FoodBookingId = foodbooking.FoodBookingId,
            ClientReferenceId = foodbooking.ClientReferenceId,
            NumberOfGuests = foodbooking.NumberOfGuests,
            MenuId = foodbooking.MenuId
        });
    }

    // DELETE: api/FoodBooking/5
    [HttpDelete("{foodbookingid:int}")]
    public async Task<IActionResult> DeleteFoodBooking(int? foodbookingid)
    {
        var foodbooking = await _context.FoodBookings.FindAsync(foodbookingid);
        if (foodbooking == null)
        {
            return NotFound();
        }

        _context.FoodBookings.Remove(foodbooking);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FoodBookingExists(int? foodbookingid)
    {
        return _context.FoodBookings.Any(e => e.FoodBookingId == foodbookingid);
    }
}
