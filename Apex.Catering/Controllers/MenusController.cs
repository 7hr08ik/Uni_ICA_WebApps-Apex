using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

[Route("api/[controller]")]
[ApiController]
public class MenusController : ControllerBase
{
    // Dependency injection of the MenuDbContext
    private readonly MenuDbContext _context;
    public MenusController(MenuDbContext context)
    {
        _context = context;
    }

    // GET: api/Menu
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Menu>>> GetMenu()
    {
        return await _context.Menus.ToListAsync();
    }

    // GET: api/Menu/5
    // Add :int as workaround for issue with routing and int parameters in the URL
    [HttpGet("{menuid:int}")]
    public async Task<ActionResult<Menu>> GetMenu(int menuid)
    {
        var menu = await _context.Menus.FindAsync(menuid);

        if (menu == null)
        {
            return NotFound();
        }

        return menu;
    }

    // PUT: api/Menu/5
    // Add :int as workaround for issue with routing and int parameters in the URL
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
    // Add :int as workaround for issue with routing and int parameters in the URL
    [HttpPost]
    public async Task<ActionResult<Menu>> PostMenu(Menu menu)
    {
        _context.Menus.Add(menu);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMenu", new { menuid = menu.MenuId }, menu);
    }

    // DELETE: api/Menu/5
    // Add :int as workaround for issue with routing and int parameters in the URL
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
