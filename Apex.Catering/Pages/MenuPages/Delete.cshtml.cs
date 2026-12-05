using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.MenuPages;

public class DeleteModel : PageModel
{
    private readonly MenuDbContext _context;

    public DeleteModel(MenuDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Menu Menu { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? menuid)
    {
        if (menuid is null)
        {
            return NotFound();
        }

        var menu = await _context.Menus.FirstOrDefaultAsync(m => m.MenuId == menuid);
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

    public async Task<IActionResult> OnPostAsync(int? menuid)
    {
        if (menuid is null)
        {
            return NotFound();
        }

        var menu = await _context.Menus.FindAsync(menuid);
        if (menu != null)
        {
            Menu = menu;
            _context.Menus.Remove(Menu);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
