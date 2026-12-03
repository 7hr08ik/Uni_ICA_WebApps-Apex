using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

// Add :int as workaround for issue with read write

/// <summary>
/// Provides API endpoints for managing food bookings.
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
    public async Task<ActionResult<IEnumerable<FoodBooking>>> GetFoodBooking()
    {
        return await _context.FoodBookings.ToListAsync();
    }

    // GET: api/FoodBooking/5
    [HttpGet("{foodbookingid:int}")]
    public async Task<ActionResult<FoodBooking>> GetFoodBooking(int foodbookingid)
    {
        var foodbooking = await _context.FoodBookings.FindAsync(foodbookingid);

        if (foodbooking == null)
        {
            return NotFound();
        }

        return foodbooking;
    }

    // POST: api/FoodBooking
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FoodBooking>> PostFoodBooking(FoodBooking foodbooking)
    {
        _context.FoodBookings.Add(foodbooking);
        await _context.SaveChangesAsync();

        // Returns FoodBooking as confirmation
        return CreatedAtAction("GetFoodBooking", new { foodbookingid = foodbooking.FoodBookingId }, foodbooking);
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

        //return NoContent();
        // Returns FoodBooking as confirmation
        return CreatedAtAction("GetFoodBooking", new { foodbookingid = foodbooking.FoodBookingId }, foodbooking);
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
