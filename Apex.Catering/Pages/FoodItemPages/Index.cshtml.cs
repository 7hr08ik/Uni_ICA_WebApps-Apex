using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodItemPages;

public class IndexModel : PageModel
{
    private readonly MenuDbContext _context;

    public IndexModel(MenuDbContext context)
    {
        _context = context;
    }

    public IList<FoodItem> FoodItems { get; set; } = default!;

    public async Task OnGetAsync()
    {
        FoodItems = await _context.FoodItems.ToListAsync();
    }
}
