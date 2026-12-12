using Apex.Events.Dtos;
using Apex.Events.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Apex.Events.Pages.MenuPages;

public class IndexModel : PageModel
{
    private readonly CateringService _cateringService;

    public IndexModel(CateringService cateringService)
    {
        _cateringService = cateringService;
    }

    public List<MenuDto> Menus { get; set; } = new();
    public string? CateringError { get; set; }

    public async Task OnGetAsync()
    {
        Menus = await _cateringService.GetMenusAsync() ?? new();
        if (Menus.Count == 0)
        {
            CateringError = "Could not load menus from the Catering API. Is the Catering service running?";
        }
    }
}
