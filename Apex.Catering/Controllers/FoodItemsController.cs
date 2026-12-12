using Apex.Catering.Data;
using Apex.Catering.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Provides API endpoints for managing food items.
/// Added :int as workaround for issue with read write. 
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class FoodItemsController : ControllerBase
{
    private readonly MenuDbContext _context;
    public FoodItemsController(MenuDbContext context)
    {
        _context = context;
    }

    // GET: Full list of all food items from api/FoodItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodItemDto>>> GetFoodItem()
    {
        // Map entities to DTOs
        var items = await _context.FoodItems.ToListAsync();
        return Ok(items.Select(i => new FoodItemDto
        {
            FoodItemId = i.FoodItemId,
            Description = i.Description,
            UnitPrice = i.UnitPrice
        }));
    }

    // GET: Get a specific food item by ID from api/FoodItem/5
    [HttpGet("{fooditemid:int}")]
    public async Task<ActionResult<FoodItemDto>> GetFoodItem(int fooditemid)
    {
        var fooditem = await _context.FoodItems.FindAsync(fooditemid);

        if (fooditem == null)
        {
            return NotFound();
        }

        // Map entity to DTO
        return new FoodItemDto
        {
            FoodItemId = fooditem.FoodItemId,
            Description = fooditem.Description,
            UnitPrice = fooditem.UnitPrice
        };
    }

    // PUT: Update a specific food item by ID from api/FoodItem/5
    [HttpPut("{fooditemid:int}")]
    public async Task<IActionResult> PutFoodItem(int? fooditemid, FoodItem fooditem)
    {
        if (fooditemid != fooditem.FoodItemId)
        {
            return BadRequest();
        }

        _context.Entry(fooditem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FoodItemExists(fooditemid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: Create a new food item from api/FoodItem
    [HttpPost]
    public async Task<ActionResult<FoodItemDto>> PostFoodItem(FoodItem fooditem)
    {
        _context.FoodItems.Add(fooditem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFoodItem", new { fooditemid = fooditem.FoodItemId }, new FoodItemDto
        {
            FoodItemId = fooditem.FoodItemId,
            Description = fooditem.Description,
            UnitPrice = fooditem.UnitPrice
        });
    }

    // DELETE: Delete a specific food item by ID from api/FoodItem/5
    [HttpDelete("{fooditemid:int}")]
    public async Task<IActionResult> DeleteFoodItem(int? fooditemid)
    {
        var fooditem = await _context.FoodItems.FindAsync(fooditemid);
        if (fooditem == null)
        {
            return NotFound();
        }

        _context.FoodItems.Remove(fooditem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FoodItemExists(int? fooditemid)
    {
        return _context.FoodItems.Any(e => e.FoodItemId == fooditemid);
    }
}
