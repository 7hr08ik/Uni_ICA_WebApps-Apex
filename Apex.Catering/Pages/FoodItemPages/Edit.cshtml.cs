using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodItemPages;

public class EditModel : PageModel
{
    private readonly MenuDbContext _context;

    public EditModel(MenuDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public FoodItem FoodItem { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? fooditemid)
    {
        if (fooditemid is null)
        {
            return NotFound();
        }

        var item = await _context.FoodItems.FirstOrDefaultAsync(m => m.FoodItemId == fooditemid);
        if (item is null)
        {
            return NotFound();
        }
        FoodItem = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(FoodItem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FoodItemExists(FoodItem.FoodItemId))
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

    private bool FoodItemExists(int fooditemid)
    {
        return _context.FoodItems.Any(e => e.FoodItemId == fooditemid);
    }
}
