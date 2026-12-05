using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.StaffPages;

public class DeleteModel : PageModel
{
    private readonly EventsDbContext _context;

    public DeleteModel(EventsDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? staffid)
    {
        if (staffid is null)
        {
            return NotFound();
        }

        var staff = await _context.Staff.FindAsync(staffid);
        if (staff != null)
        {
            Staff = staff;
            _context.Staff.Remove(Staff);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
