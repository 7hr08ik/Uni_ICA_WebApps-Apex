using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.StaffPages;

public class DeleteModel : PageModel
{
    private readonly StaffService _staffService;

    public DeleteModel(StaffService staffService)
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
        else
        {
            Staff = staff;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? staffid)
    {
        if (staffid is null)
        {
            return NotFound();
        }

        // Hard-delete: the service removes the staff member from the DB
        await _staffService.DeleteStaff(staffid.Value);

        return RedirectToPage("./Index");
    }
}