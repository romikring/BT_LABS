using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Habrusionok.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class DetailsModel : PageModel
{
    public IActionResult OnGet(int? id)
    {
        return RedirectToPage("./Index");
    }
}
