using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.GuestPages;

public class EditModel : PageModel
{
    private readonly GuestService _guestService;

    public EditModel(GuestService guestService)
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // The service anonymises first when the "anonymise" box is ticked 
        var outcome = await _guestService.UpdateGuest(Guest);
        if (outcome == GuestEditOutcome.GuestNotFound)
        {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}