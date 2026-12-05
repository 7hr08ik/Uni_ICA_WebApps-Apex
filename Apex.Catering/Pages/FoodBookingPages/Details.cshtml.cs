using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodBookingPages;

public class DetailsModel : PageModel
{
    private readonly MenuDbContext _context;

    public DetailsModel(MenuDbContext context)
    {
        _context = context;
    }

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
}
