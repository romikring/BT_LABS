using Microsoft.AspNetCore.Mvc;

namespace Habrusionok.UI.ViewComponents;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
