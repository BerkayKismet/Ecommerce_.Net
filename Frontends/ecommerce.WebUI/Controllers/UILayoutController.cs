using Microsoft.AspNetCore.Mvc;

namespace ecommerce.WebUI.Controllers
{
    public class UILayoutController : Controller
    {
        public IActionResult _UILayout()
        {
            return View();
        }
    }
}
