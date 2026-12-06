using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Venues.Data;

namespace Apex.Venues.Pages.EventTypePages;

public class EditModel : PageModel
{
    private readonly VenuesDbContext _context;

    public EditModel(VenuesDbContext context)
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
        EventType = et;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(EventType).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EventTypeExists(EventType.Id))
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

    private bool EventTypeExists(string id)
    {
        return _context.EventTypes.Any(e => e.Id == id);
    }
}
