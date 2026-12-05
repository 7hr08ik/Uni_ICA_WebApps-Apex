using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.StaffPages;

public class EditModel : PageModel
{
    private readonly EventsDbContext _context;

    public EditModel(EventsDbContext context)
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

        _context.Attach(Staff).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StaffExists(Staff.StaffId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool StaffExists(int staffid)
    {
        return _context.Staff.Any(e => e.StaffId == staffid);
    }
}
