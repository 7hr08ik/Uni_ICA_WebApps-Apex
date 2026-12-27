using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.EventPages;

/// <summary>
/// Provides the page model for creating events.
/// </summary>
public class CreateModel : PageModel
{
    private readonly VenuesService _venuesService;
    private readonly EventService _eventService;

    public CreateModel(VenuesService venuesService, EventService eventService)
    {
        _venuesService = venuesService;
        _eventService = eventService;
    }

    // Create variables
    public List<EventTypeDto> EventTypes { get; set; } = new();
    public List<AvailabilityDto> AvailableVenues { get; set; } = new();
    public List<DateTime> MonthOptions { get; set; } = new();
    public List<DateTime> DateOptions { get; set; } = new();
    public string? VenueError { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? SelectedEventTypeId { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? SelectedVenueCode { get; set; }
    [BindProperty(SupportsGet = true)]
    public DateTime? SelectedMonth { get; set; }
    [BindProperty(SupportsGet = true)]
    public DateTime? SelectedEventDate { get; set; }

    // Main page loop
    public async Task OnGetAsync()
    {
        // Variables
        Event.EventDate = SelectedEventDate ?? default;
        Event.EventTypeId = SelectedEventTypeId ?? string.Empty;
        EventTypes = await _venuesService.GetEventTypesAsync() ?? new();

        // Sanity Check
        if (EventTypes.Count == 0)
        {
            VenueError = "Could not load event types from the Venues API.";
        }

        // `SelectedEventTypeId` may be null, so added this check to fix the warning
        if (string.IsNullOrWhiteSpace(SelectedEventTypeId))
        {
            return;
        }

        // Fetch all availabile venues for the chosen type.
        var availability = await _eventService.GetVenueAvailability(SelectedEventTypeId);
        AvailableVenues = availability
            .GroupBy(a => a.Code.Trim())
            .Select(group => group.First())
            .ToList();

        // Check for none
        if (AvailableVenues.Count == 0)
        {
            VenueError = "No venues available for the selected event type.";
            return;
        }

        // Filter the availability to only include the selected venue code, if any.
        var venueRows = availability.Where(a => a.Code.Trim() == SelectedVenueCode?.Trim()).ToList();
        if (string.IsNullOrWhiteSpace(SelectedVenueCode) || venueRows.Count == 0)
        {
            // A venue with no slot for this type leaves the month and date lists empty.
            return;
        }

        MonthOptions = venueRows
            .Select(a => new DateTime(a.Date.Year, a.Date.Month, 1))
            .Distinct()
            .OrderBy(month => month)
            .ToList();

        // When month is selected, filter the availability to only include that month.
        if (SelectedMonth.HasValue)
        {
            DateOptions = venueRows
                .Where(a => a.Date.Year == SelectedMonth.Value.Year && a.Date.Month == SelectedMonth.Value.Month)
                .Select(a => a.Date.Date)
                .Distinct()
                .OrderBy(date => date)
                .ToList();
        }
    }

    [BindProperty]
    public Event Event { get; set; } = new()
    {
        Title = string.Empty,
        EventTypeId = string.Empty
    };

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            // Keep what the user picked so the wizard re-renders with their choices intact.
            SelectedEventDate = Event.EventDate;
            SelectedEventTypeId = Event.EventTypeId;
            SelectedVenueCode = Event.VenueCode;
            return Page();
        }

        // Reserve the venue via the Venues API. 
        // If Venues is unavailable print error.
        var result = await _eventService.CreateEvent(Event);
        if (result.ReservationFailed)
        {
            VenueError = "Could not reserve the venue via the Venues API. The event was created without a reservation.";
        }

        // After creating an event goto guest booking, with the new event already picked.
        return RedirectToPage("/GuestPages/Book", new { SelectedEventId = Event.EventId });
    }
}