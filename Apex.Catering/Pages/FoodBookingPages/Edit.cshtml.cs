using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodBookingPages;

public class EditModel : PageModel
{
    private readonly MenuDbContext _context;

    public EditModel(MenuDbContext context)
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
        FoodBooking = booking;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(FoodBooking).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FoodBookingExists(FoodBooking.FoodBookingId))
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

    private bool FoodBookingExists(int foodbookingid)
    {
        return _context.FoodBookings.Any(e => e.FoodBookingId == foodbookingid);
    }
}
