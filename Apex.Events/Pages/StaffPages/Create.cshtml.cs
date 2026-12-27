using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.StaffPages;

public class CreateModel : PageModel
{
    private readonly StaffService _staffService;

    public CreateModel(StaffService staffService)
    {
        _staffService = staffService;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Staff Staff { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _staffService.CreateStaff(Staff);

        return RedirectToPage("./Index");
    }
}