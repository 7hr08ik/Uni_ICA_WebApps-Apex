using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.EventPages;

public class IndexModel : PageModel
{
    private readonly EventService _eventService;

    public IndexModel(EventService eventService)
    {
        _eventService = eventService;
    }

    // Create a new list of all the Events
    public IList<Event> Events { get; set; } = default!;

    //Processes to run when loading the page.
    public async Task OnGetAsync()
    {
        // Calculate the number off guests attending.
        Events = await _eventService.GetAllEventsWithBookingsAsync();
    }
}