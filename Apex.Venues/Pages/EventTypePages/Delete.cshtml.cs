using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.EventTypePages;

public class DeleteModel : PageModel
{
    private readonly VenuesDbContext _context;

    public DeleteModel(VenuesDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(string? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var et = await _context.EventTypes.FindAsync(id);
        if (et != null)
        {
            EventType = et;
            _context.EventTypes.Remove(EventType);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
