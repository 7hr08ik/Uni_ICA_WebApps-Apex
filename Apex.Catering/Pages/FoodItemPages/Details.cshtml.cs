using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodItemPages;

public class DetailsModel : PageModel
{
    private readonly MenuDbContext _context;

    public DetailsModel(MenuDbContext context)
    {
        _context = context;
    }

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
}
