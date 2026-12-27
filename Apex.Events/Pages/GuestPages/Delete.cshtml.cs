using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.GuestPages;

public class DeleteModel : PageModel
{
    private readonly GuestService _guestService;

    public DeleteModel(GuestService guestService)
    {
        _guestService = guestService;
    }

    [BindProperty]
    public Guest Guest { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? guestid)
    {
        if (guestid is null)
        {
            return NotFound();
        }

        var guest = await _guestService.GetGuestById(guestid.Value);
        if (guest is null)
        {
            return NotFound();
        }
        else
        {
            Guest = guest;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? guestid)
    {
        if (guestid is null)
        {
            return NotFound();
        }

        // Hard-delete: the guest's bookings cascade with the row. Redirects either way,
        // exactly as at baseline.
        await _guestService.DeleteGuestAsync(guestid.Value);

        return RedirectToPage("./Index");
    }
}