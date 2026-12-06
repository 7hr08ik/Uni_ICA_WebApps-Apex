using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.EventTypePages;

public class DetailsModel : PageModel
{
    private readonly VenuesDbContext _context;

    public DetailsModel(VenuesDbContext context)
    {
        _context = context;
    }

    public EventType EventType { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(string? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var et = await _context.EventTypes.FirstOrDefaultAsync(m => m.Id == id);
        if (et is null)
        {
            return NotFound();
        }
        else
        {
            EventType = et;
        }

        return Page();
    }
}
