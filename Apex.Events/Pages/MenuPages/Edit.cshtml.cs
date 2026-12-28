using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.MenuPages;

public class EditModel : PageModel
{
    private readonly CateringService _cateringService;

    public EditModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    [BindProperty]
    public MenuDto Menu { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? menuId)
    {
        if (menuId is null)
        {
            return NotFound();
        }

        var menu = await _cateringService.GetMenuAsync(menuId.Value);
        if (menu is null)
        {
            return NotFound();
        }

        Menu = menu;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? menuId)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (menuId is null)
        {
            return NotFound();
        }

        var success = await _cateringService.UpdateMenuAsync(menuId.Value, Menu);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, "Could not update the menu. Is the Catering API running?");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}