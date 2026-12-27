using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.EventPages;

public class EditModel : PageModel
{
    private readonly EventService _eventService;

    public EditModel(EventService eventService)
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
        Event = ev;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // The service locks date/type to the stored values, and updates the reservation
        var outcome = await _eventService.UpdateEvent(Event);
        if (outcome == EventEditOutcome.EventNotFound)
        {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}