using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;
using Apex.Events.Dtos;
using Apex.Venues.Dtos;
using Apex.Events.Services;

namespace Apex.Events.Pages.EventPages;

public class DetailsModel : PageModel
{
    private readonly EventsDbContext _context;
    private readonly VenuesService _venuesService;

    public DetailsModel(EventsDbContext context, VenuesService venuesService)
    {
        _context = context;
        _venuesService = venuesService;
    }

    public Event Event { get; set; } = default!;
    public Apex.Venues.Dtos.ReservationGetDto? Reservation { get; set; }
    public string? VenueError { get; set; }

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

        if (!string.IsNullOrWhiteSpace(ev.ReservationReference))
        {
            Reservation = await _venuesService.GetReservationAsync(ev.ReservationReference);
            if (Reservation is null)
            {
                VenueError = "Could not load reservation details from the Venues API.";
            }
        }

        return Page();
    }
}
