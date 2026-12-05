using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.MenuPages;

public class EditModel : PageModel
{
    private readonly MenuDbContext _context;

    public EditModel(MenuDbContext context)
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
        Menu = menu;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Menu).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MenuExists(Menu.MenuId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool MenuExists(int menuid)
    {
        return _context.Menus.Any(e => e.MenuId == menuid);
    }
}
