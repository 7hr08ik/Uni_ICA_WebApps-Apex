using Apex.Events.Data;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.StaffPages;

public class IndexModel : PageModel
{
    private readonly StaffService _staffService;

    public IndexModel(StaffService staffService)
    {
        _staffService = staffService;
    }

    public IList<Staff> Staff { get; set; } = default!;

    public async Task OnGetAsync()
    {
        // Every staff member, for the table view.
        Staff = await _staffService.GetAllStaff();
    }
}