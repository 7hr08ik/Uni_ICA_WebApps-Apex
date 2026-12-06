using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.VenuePages;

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
    public Venue Venue { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Venues.Add(Venue);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
