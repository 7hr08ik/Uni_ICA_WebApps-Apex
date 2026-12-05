using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Events.Data;

namespace Apex.Events.Pages.StaffPages;

public class IndexModel : PageModel
{
    private readonly EventsDbContext _context;

    public IndexModel(EventsDbContext context)
    {
        _context = context;
    }

    public IList<Staff> Staff { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Staff = await _context.Staff.ToListAsync();
    }
}
