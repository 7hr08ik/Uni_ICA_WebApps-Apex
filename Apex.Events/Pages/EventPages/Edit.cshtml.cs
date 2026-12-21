using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Pages.EventPages;

public class EditModel : PageModel
{
    private readonly EventsDbContext _context;
    private readonly VenuesService _venuesService;

    public EditModel(EventsDbContext context, VenuesService venuesService)
    {
        _context = context;
        _venuesService = venuesService;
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
        Event = ev;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _context.Events.FirstOrDefaultAsync(m => m.EventId == Event.EventId);
        if (existing is null)
        {
            return NotFound();
        }

        // Date and type can't be changed once an event exists, so keep what's already stored.
        Event.EventDate = existing.EventDate;
        Event.EventTypeId = existing.EventTypeId;

        var venueChanged = existing.VenueCode != Event.VenueCode
                           || existing.EventDate != Event.EventDate;

        if (venueChanged)
        {
            // Free the old reservation, then create a new one for the new venue/date.
            if (!string.IsNullOrWhiteSpace(existing.ReservationReference))
            {
                await _venuesService.DeleteReservationAsync(existing.ReservationReference);
            }

            if (!string.IsNullOrWhiteSpace(Event.VenueCode) && Event.EventDate != default)
            {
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
                Event.ReservationReference = reservation?.Reference;
            }
            else
            {
                Event.ReservationReference = null;
            }
        }
        else
        {
            Event.ReservationReference = existing.ReservationReference;
        }

        _context.Attach(Event).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EventExists(Event.EventId))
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

    private bool EventExists(int eventid)
    {
        return _context.Events.Any(e => e.EventId == eventid);
    }
}
