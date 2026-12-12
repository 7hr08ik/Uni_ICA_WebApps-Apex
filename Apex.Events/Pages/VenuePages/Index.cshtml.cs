using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.VenuePages;

public class IndexModel : PageModel
{
    private readonly VenuesService _venuesService;

    public IndexModel(VenuesService venuesService)
    {
        _venuesService = venuesService;
    }

    public List<EventTypeDto> EventTypes { get; set; } = new();
    public List<AvailabilityDto> AvailableVenues { get; set; } = new();
    public string? VenueError { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? EventTypeId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? BeginDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? EndDate { get; set; }

    public async Task OnGetAsync()
    {
        EventTypes = await _venuesService.GetEventTypesAsync() ?? new();
        if (EventTypes.Count == 0)
        {
            VenueError = "Could not load event types from the Venues API. Is the Venues service running?";
        }

        if (!string.IsNullOrWhiteSpace(EventTypeId) && BeginDate.HasValue)
        {
            AvailableVenues = await _venuesService.GetAvailabilityAsync(EventTypeId, BeginDate.Value, EndDate) ?? new();
            if (AvailableVenues.Count == 0)
            {
                VenueError = "No venues available for the selected event type and date range.";
            }
        }
    }
}
