using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.EventPages;

public class SoftDeleteModel : PageModel
{
    private readonly EventService _eventService;

    public SoftDeleteModel(EventService eventService)
    {
        _eventService = eventService;
    }

    [BindProperty]
    public Event Event { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? eventid)
    {
        if (eventid is null)
        {
            return NotFound();
        }

        var ev = await _eventService.GetEventById(eventid.Value);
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

        // Call the soft delete function in the service file
        await _eventService.SoftDeleteEvent(eventid.Value);

        return RedirectToPage("./Index");
    }
}