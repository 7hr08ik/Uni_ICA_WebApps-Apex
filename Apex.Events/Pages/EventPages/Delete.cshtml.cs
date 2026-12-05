using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.EventPages;

public class DeleteModel : PageModel
{
    private readonly EventsDbContext _context;

    public DeleteModel(EventsDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Event Event { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? eventid)
    {
        if (eventid is null)
        {
            return NotFound();
        }

        var ev = await _context.Events.FirstOrDefaultAsync(m => m.EventId == eventid);
        if (ev is null)
        {
            return NotFound();
        }
        else
        {
            Event = ev;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? eventid)
    {
        if (eventid is null)
        {
            return NotFound();
        }

        var ev = await _context.Events.FindAsync(eventid);
        if (ev != null)
        {
            Event = ev;
            _context.Events.Remove(Event);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
