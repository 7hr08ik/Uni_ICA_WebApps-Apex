using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.FoodBookingPages;

public class IndexModel : PageModel
{
    private readonly MenuDbContext _context;

    public IndexModel(MenuDbContext context)
    {
        _context = context;
    }

    public IList<FoodBooking> FoodBookings { get; set; } = default!;

    public async Task OnGetAsync()
    {
        FoodBookings = await _context.FoodBookings.ToListAsync();
    }
}
