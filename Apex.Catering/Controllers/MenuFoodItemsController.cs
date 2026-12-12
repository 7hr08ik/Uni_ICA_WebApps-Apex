using Apex.Catering.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Provides API endpoints for managing menu food items.
/// Added :int as workaround for issue with read write. 
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class MenuFoodItemsController : ControllerBase
{
    private readonly MenuDbContext _context;
    public MenuFoodItemsController(MenuDbContext context)
    {
        _context = context;
    }

    // GET: api/MenuFoodItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuFoodItem>>> GetMenuFoodItem()
    {
        return await _context.MenuFoodItems.ToListAsync();
    }

    // GET: api/MenuFoodItem/5
    [HttpGet("{menuid:int}")]
    public async Task<ActionResult<MenuFoodItem>> GetMenuFoodItem(int menuid)
    {
        var menufooditem = await _context.MenuFoodItems.FindAsync(menuid);

        if (menufooditem == null)
        {
            return NotFound();
        }

        return menufooditem;
    }

    // PUT: api/MenuFoodItem/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{menuid:int}")]
    public async Task<IActionResult> PutMenuFoodItem(int? menuid, MenuFoodItem menufooditem)
    {
        if (menuid != menufooditem.MenuId)
        {
            return BadRequest();
        }

        _context.Entry(menufooditem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MenuFoodItemExists(menuid))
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

    // POST: api/MenuFoodItem
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MenuFoodItem>> PostMenuFoodItem(MenuFoodItem menufooditem)
    {
        _context.MenuFoodItems.Add(menufooditem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMenuFoodItem", new { menuid = menufooditem.MenuId }, menufooditem);
    }

    // DELETE: api/MenuFoodItem/5
    [HttpDelete("{menuid:int}")]
    public async Task<IActionResult> DeleteMenuFoodItem(int? menuid)
    {
        var menufooditem = await _context.MenuFoodItems.FindAsync(menuid);
        if (menufooditem == null)
        {
            return NotFound();
        }

        _context.MenuFoodItems.Remove(menufooditem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MenuFoodItemExists(int? menuid)
    {
        return _context.MenuFoodItems.Any(e => e.MenuId == menuid);
    }
}
