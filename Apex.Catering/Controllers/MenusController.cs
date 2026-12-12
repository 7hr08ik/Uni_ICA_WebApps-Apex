using Apex.Catering.Data;
using Apex.Catering.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Provides API endpoints for managing menus.
/// Added :int as workaround for issue with read write. 
/// </summary>
/// <remarks>Supports retrieving, creating, updating, and deleting menu records.</remarks>
[Route("api/[controller]")]
[ApiController]
public class MenusController : ControllerBase
{
    private readonly MenuDbContext _context;
    public MenusController(MenuDbContext context)
    {
        _context = context;
    }

    // GET: api/Menu
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuDto>>> GetMenu()
    {
        // Map entities to DTOs
        var menus = await _context.Menus
            .Include(m => m.MenuFoodItems).ThenInclude(mfi => mfi.FoodItem)
            .ToListAsync();

        return Ok(menus.Select(m => new MenuDto
        {
            MenuId = m.MenuId,
            MenuName = m.MenuName,
            Items = m.MenuFoodItems?.Where(mfi => mfi.FoodItem != null)
                .Select(mfi => new FoodItemDto
                {
                    FoodItemId = mfi.FoodItem!.FoodItemId,
                    Description = mfi.FoodItem.Description,
                    UnitPrice = mfi.FoodItem.UnitPrice
                }).ToList() ?? new()
        }));
    }

    // GET: api/Menu/5
    [HttpGet("{menuid:int}")]
    public async Task<ActionResult<MenuDto>> GetMenu(int menuid)
    {
        var menu = await _context.Menus
            .Include(m => m.MenuFoodItems).ThenInclude(mfi => mfi.FoodItem)
            .FirstOrDefaultAsync(m => m.MenuId == menuid);

        if (menu == null)
        {
            return NotFound();
        }

        // Map entity to DTO
        return new MenuDto
        {
            MenuId = menu.MenuId,
            MenuName = menu.MenuName,
            Items = menu.MenuFoodItems?.Where(mfi => mfi.FoodItem != null)
                .Select(mfi => new FoodItemDto
                {
                    FoodItemId = mfi.FoodItem!.FoodItemId,
                    Description = mfi.FoodItem.Description,
                    UnitPrice = mfi.FoodItem.UnitPrice
                }).ToList() ?? new()
        };
    }

    // PUT: api/Menu/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{menuid:int}")]
    public async Task<IActionResult> PutMenu(int? menuid, Menu menu)
    {
        if (menuid != menu.MenuId)
        {
            return BadRequest();
        }

        _context.Entry(menu).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MenuExists(menuid))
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

    // POST: api/Menu
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MenuDto>> PostMenu(Menu menu)
    {
        _context.Menus.Add(menu);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMenu", new { menuid = menu.MenuId }, new MenuDto
        {
            MenuId = menu.MenuId,
            MenuName = menu.MenuName
        });
    }

    // DELETE: api/Menu/5
    [HttpDelete("{menuid:int}")]
    public async Task<IActionResult> DeleteMenu(int? menuid)
    {
        var menu = await _context.Menus.FindAsync(menuid);
        if (menu == null)
        {
            return NotFound();
        }

        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MenuExists(int? menuid)
    {
        return _context.Menus.Any(e => e.MenuId == menuid);
    }
}
