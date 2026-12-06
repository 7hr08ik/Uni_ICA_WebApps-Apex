using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.ReservationPages;

public class CreateModel : PageModel
{
    private readonly VenuesDbContext _context;

    public CreateModel(VenuesDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Reservation Reservation { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Reservations.Add(Reservation);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
