using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

[Route("api/[controller]")]
[ApiController]
public class FoodItemsController : ControllerBase
{
    // Dependency injection of the MenuDbContext
    private readonly MenuDbContext _context;
    public FoodItemsController(MenuDbContext context)
    {
        _context = context;
    }

    // GET: api/FoodItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodItem>>> GetFoodItem()
    {
        return await _context.FoodItems.ToListAsync();
    }

    // GET: api/FoodItem/5
    // Add :int as workaround for issue with routing and int parameters in the URL
    [HttpGet("{fooditemid:int}")]
    public async Task<ActionResult<FoodItem>> GetFoodItem(int fooditemid)
    {
        var fooditem = await _context.FoodItems.FindAsync(fooditemid);

        if (fooditem == null)
        {
            return NotFound();
        }

        return fooditem;
    }

    // PUT: api/FoodItem/5
    // Add :int as workaround for issue with routing and int parameters in the URL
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

    // POST: api/FoodItem
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FoodItem>> PostFoodItem(FoodItem fooditem)
    {
        _context.FoodItems.Add(fooditem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFoodItem", new { fooditemid = fooditem.FoodItemId }, fooditem);
    }

    // DELETE: api/FoodItem/5
    // Add :int as workaround for issue with routing and int parameters in the URL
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
