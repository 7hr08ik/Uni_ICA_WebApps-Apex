using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.EventPages;

/// <summary>
/// Provides the page model for creating events.
/// Here is where all the processing happens for the page.
/// </summary>
public class CreateModel : PageModel
{
    private readonly EventsDbContext _context;
    private readonly VenuesService _venuesService;

    public CreateModel(EventsDbContext context, VenuesService venuesService)
    {
        _context = context;
        _venuesService = venuesService;
    }

    public List<EventTypeDto> EventTypes { get; set; } = new();
    public List<AvailabilityDto> AvailableVenues { get; set; } = new();
    public string? VenueError { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SelectedEventTypeId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? SelectedEventDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime SelectedEndDate { get; set; } = DateTime.Now.AddYears(1);

    public async Task OnGetAsync()
    {
        Event.EventDate = SelectedEventDate ?? default;
        Event.EventTypeId = SelectedEventTypeId ?? string.Empty;

        EventTypes = await _venuesService.GetEventTypesAsync() ?? new();
        if (EventTypes.Count == 0)
        {
            VenueError = "Could not load event types from the Venues API. Is the Venues service running?";
        }

        if (!string.IsNullOrWhiteSpace(SelectedEventTypeId) && SelectedEventDate.HasValue)
        {
            AvailableVenues = await _venuesService.GetAvailabilityAsync(SelectedEventTypeId, SelectedEventDate.Value, SelectedEndDate) ?? new();
            if (AvailableVenues.Count == 0)
            {
                VenueError = "No venues available for the selected event type and date.";
            }
        }

        // Auto-populate the reservation reference (venue + date) by default.
        if (!string.IsNullOrWhiteSpace(Event.VenueCode) && Event.EventDate != default)
        {
            Event.ReservationReference = $"{Event.VenueCode}{Event.EventDate:yyyyMMdd}";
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
            SelectedEventDate = Event.EventDate;
            SelectedEventTypeId = Event.EventTypeId;
            EventTypes = await _venuesService.GetEventTypesAsync() ?? new();
            if (!string.IsNullOrWhiteSpace(Event.EventTypeId) && Event.EventDate != default)
            {
                AvailableVenues = await _venuesService.GetAvailabilityAsync(Event.EventTypeId, Event.EventDate, SelectedEndDate) ?? new();
            }
            return Page();
        }

        // Auto-populate the reference by default (venue + date).
        if (string.IsNullOrWhiteSpace(Event.ReservationReference) && !string.IsNullOrWhiteSpace(Event.VenueCode) && Event.EventDate != default)
        {
            Event.ReservationReference = $"{Event.VenueCode}{Event.EventDate:yyyyMMdd}";
        }

        // Reserve the venue via the Venues API. If Venues is unavailable,
        // proceed without a reference (graceful degradation).
        if (!string.IsNullOrWhiteSpace(Event.VenueCode) && Event.EventDate != default)
        {
            // Venues stores availability dates with a time component; match the exact
            // availability entry so the POST date compares equal.
            var availabilityDate = Event.EventDate;
            var availability = await _venuesService.GetAvailabilityAsync(Event.EventTypeId, Event.EventDate, Event.EventDate);
            var match = availability?.FirstOrDefault(a => a.Code.Trim() == Event.VenueCode && a.Date.Date == Event.EventDate.Date);
            if (match is not null)
            {
                availabilityDate = match.Date;
            }

            var reservation = await _venuesService.CreateReservationAsync(new Apex.Events.Dtos.ReservationPostDto
            {
                EventDate = availabilityDate,
                VenueCode = Event.VenueCode
            });
            if (reservation is not null)
            {
                Event.ReservationReference = reservation.Reference;
            }
            else
            {
                VenueError = "Could not reserve the venue via the Venues API. The event was created without a reservation.";
            }
        }

        _context.Events.Add(Event);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
