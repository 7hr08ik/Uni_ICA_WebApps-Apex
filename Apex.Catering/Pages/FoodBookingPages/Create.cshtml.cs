using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodBookingPages;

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
    public FoodBooking FoodBooking { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.FoodBookings.Add(FoodBooking);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
