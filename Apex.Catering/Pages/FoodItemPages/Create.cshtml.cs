using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodItemPages;

public class CreateModel : PageModel
{
    private readonly MenuDbContext _context;

    public CreateModel(MenuDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public FoodItem FoodItem { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.FoodItems.Add(FoodItem);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
