using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.StaffPages;

public class EditModel : PageModel
{
    private readonly StaffService _staffService;

    public EditModel(StaffService staffService)
    {
        _staffService = staffService;
    }

    [BindProperty]
    public Staff Staff { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? staffid)
    {
        if (staffid is null)
        {
            return NotFound();
        }

        var staff = await _staffService.GetStaffById(staffid.Value);
        if (staff is null)
        {
            return NotFound();
        }
        Staff = staff;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var outcome = await _staffService.UpdateStaff(Staff);
        if (outcome == StaffEditOutcome.StaffNotFound)
        {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}