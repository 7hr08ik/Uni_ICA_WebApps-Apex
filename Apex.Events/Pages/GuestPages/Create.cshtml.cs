using Apex.Events.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.GuestPages;

public class CreateModel : PageModel
{
    private readonly EventsDbContext _context;

    public CreateModel(EventsDbContext context)
    {
        _context = context;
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

        _context.Guests.Add(Guest);
        await _context.SaveChangesAsync();

        // Same anonymising step as Edit.
        if (Guest.IsAnonymised)
        {
            Guest.FirstName = "Anonymised";
            Guest.LastName = $"Guest {Guest.GuestId}";
            Guest.Email = null;
            Guest.Phone = null;
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
