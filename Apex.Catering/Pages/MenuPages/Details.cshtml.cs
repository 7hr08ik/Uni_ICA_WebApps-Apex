using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.MenuPages;

public class DetailsModel : PageModel
{
    private readonly MenuDbContext _context;
    public DetailsModel(MenuDbContext context)
    {
        _context = context;
    }

    public Menu Menu { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? menuid)
    {
        if (menuid is null)
        {
            return NotFound();
        }

        var menu = await _context.Menus
            .Include(m => m.MenuFoodItems)
                .ThenInclude(mfi => mfi.FoodItem)
            .Include(m => m.FoodBookings)
            .FirstOrDefaultAsync(m => m.MenuId == menuid);
        if (menu is null)
        {
            return NotFound();
        }
        else
        {
            Menu = menu;
        }

        return Page();
    }
}
