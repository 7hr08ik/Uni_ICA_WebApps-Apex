using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.StaffPages;

public class DetailsModel : PageModel
{
    private readonly EventsDbContext _context;
    public DetailsModel(EventsDbContext context)
    {
        _context = context;
    }

    public Staff Staff { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? staffid)
    {
        if (staffid is null)
        {
            return NotFound();
        }

        var staff = await _context.Staff.FirstOrDefaultAsync(m => m.StaffId == staffid);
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
}
