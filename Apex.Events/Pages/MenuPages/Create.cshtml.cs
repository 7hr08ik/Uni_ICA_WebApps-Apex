using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.MenuPages;

public class CreateModel : PageModel
{
    private readonly CateringService _cateringService;

    public CreateModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    [BindProperty]
    public MenuDto Menu { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var created = await _cateringService.CreateMenuAsync(Menu);
        if (created is null)
        {
            ModelState.AddModelError(string.Empty, "Could not create the menu. Is the Catering API running?");
            return Page();
        }

        return RedirectToPage("./Index");
    }
}