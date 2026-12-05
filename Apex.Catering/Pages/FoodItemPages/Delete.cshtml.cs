using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodItemPages;

public class DeleteModel : PageModel
{
    private readonly MenuDbContext _context;

    public DeleteModel(MenuDbContext context)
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
        else
        {
            FoodItem = item;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? fooditemid)
    {
        if (fooditemid is null)
        {
            return NotFound();
        }

        var item = await _context.FoodItems.FindAsync(fooditemid);
        if (item != null)
        {
            FoodItem = item;
            _context.FoodItems.Remove(FoodItem);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
