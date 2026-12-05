using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Apex.Catering.Data;

namespace Apex.Catering.Pages.MenuPages;

public class IndexModel : PageModel
{
    private readonly MenuDbContext _context;

    public IndexModel(MenuDbContext context)
    {
        _context = context;
    }

    public IList<Menu> Menus { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Menus = await _context.Menus.ToListAsync();
    }
}
