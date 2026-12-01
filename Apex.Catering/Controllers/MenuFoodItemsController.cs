using Apex.Catering.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class MenuFoodItemsController : ControllerBase
{
    private readonly MenuDbContext _context;

    public MenuFoodItemsController(MenuDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuFoodItem>>> GetMenuFoodItems()
    {
        return await _context.MenuFoodItems
            .Include(menuFoodItem => menuFoodItem.Menu)
            .Include(menuFoodItem => menuFoodItem.FoodItem)
            .ToListAsync();
    }

    [HttpGet("{menuId:int}/{foodItemId:int}")]
    public async Task<ActionResult<MenuFoodItem>> GetMenuFoodItem(int menuId, int foodItemId)
    {
        var menuFoodItem = await _context.MenuFoodItems
            .Include(item => item.Menu)
            .Include(item => item.FoodItem)
            .SingleOrDefaultAsync(item => item.MenuId == menuId && item.FoodItemId == foodItemId);

        if (menuFoodItem == null)
        {
            return NotFound();
        }

        return menuFoodItem;
    }

    [HttpPut("{menuId:int}/{foodItemId:int}")]
    public async Task<IActionResult> PutMenuFoodItem(
        int menuId,
        int foodItemId,
        MenuFoodItem menuFoodItem)
    {
        if (menuId != menuFoodItem.MenuId || foodItemId != menuFoodItem.FoodItemId)
        {
            return BadRequest();
        }

        _context.Entry(menuFoodItem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await MenuFoodItemExistsAsync(menuId, foodItemId))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<MenuFoodItem>> PostMenuFoodItem(MenuFoodItem menuFoodItem)
    {
        _context.MenuFoodItems.Add(menuFoodItem);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (await MenuFoodItemExistsAsync(menuFoodItem.MenuId, menuFoodItem.FoodItemId))
            {
                return Conflict();
            }

            throw;
        }

        return CreatedAtAction(
            nameof(GetMenuFoodItem),
            new { menuId = menuFoodItem.MenuId, foodItemId = menuFoodItem.FoodItemId },
            menuFoodItem);
    }

    [HttpDelete("{menuId:int}/{foodItemId:int}")]
    public async Task<IActionResult> DeleteMenuFoodItem(int menuId, int foodItemId)
    {
        var menuFoodItem = await _context.MenuFoodItems.FindAsync(menuId, foodItemId);

        if (menuFoodItem == null)
        {
            return NotFound();
        }

        _context.MenuFoodItems.Remove(menuFoodItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private Task<bool> MenuFoodItemExistsAsync(int menuId, int foodItemId)
    {
        return _context.MenuFoodItems.AnyAsync(item =>
            item.MenuId == menuId && item.FoodItemId == foodItemId);
    }
}
