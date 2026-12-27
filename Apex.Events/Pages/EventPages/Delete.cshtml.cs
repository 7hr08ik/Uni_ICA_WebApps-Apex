using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.EventPages;

public class DeleteModel : PageModel
{
    private readonly EventService _eventService;

    public DeleteModel(EventService eventService)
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

        // The service removes the reservation and removes the row
        await _eventService.HardDeleteEvent(eventid.Value);

        return RedirectToPage("./Index");
    }
}