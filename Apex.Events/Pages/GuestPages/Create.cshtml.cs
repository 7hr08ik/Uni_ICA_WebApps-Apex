using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.GuestPages;

public class CreateModel : PageModel
{
    private readonly GuestService _guestService;

    public CreateModel(GuestService guestService)
    {
        _guestService = guestService;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Guest Guest { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // The service saves the guest, when the "anonymise" box is ticked it strips the
        // personal details and saves again
        await _guestService.CreateGuest(Guest);

        return RedirectToPage("./Index");
    }
}