using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodBookingPages;

public class DeleteModel : PageModel
{
    private readonly MenuDbContext _context;

    public DeleteModel(MenuDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public FoodBooking FoodBooking { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? foodbookingid)
    {
        if (foodbookingid is null)
        {
            return NotFound();
        }

        var booking = await _context.FoodBookings.FirstOrDefaultAsync(m => m.FoodBookingId == foodbookingid);
        if (booking is null)
        {
            return NotFound();
        }
        else
        {
            FoodBooking = booking;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? foodbookingid)
    {
        if (foodbookingid is null)
        {
            return NotFound();
        }

        var booking = await _context.FoodBookings.FindAsync(foodbookingid);
        if (booking != null)
        {
            FoodBooking = booking;
            _context.FoodBookings.Remove(FoodBooking);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
