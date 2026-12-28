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

    // GET: Full list of all menu food items from api/MenuFoodItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuFoodItem>>> GetMenuFoodItem()
    {
        return await _context.MenuFoodItems.ToListAsync();
    }

    // GET: Get a specific menu food item by ID from api/MenuFoodItem/5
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

    // PUT: Update a specific menu food item by ID from api/MenuFoodItem/5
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

    // POST: Create a new menu food item from api/MenuFoodItem
    [HttpPost]
    public async Task<ActionResult<MenuFoodItem>> PostMenuFoodItem(MenuFoodItem menufooditem)
    {
        _context.MenuFoodItems.Add(menufooditem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMenuFoodItem", new { menuid = menufooditem.MenuId }, menufooditem);
    }

    // DELETE: Delete a specific menu food item by ID from api/MenuFoodItem/5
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

    // DELETE: Delete a specific menu food item association by menu ID and food item ID from api/MenuFoodItem/5/3
    // Copilot assisted with this to fix an error where the delete was not working correctly when trying to remove a specific food item from a menu.
    [HttpDelete("{menuid:int}/{fooditemid:int}")]
    public async Task<IActionResult> DeleteMenuFoodItem(int menuid, int fooditemid)
    {
        var menufooditem = await _context.MenuFoodItems.FindAsync(menuid, fooditemid);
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
