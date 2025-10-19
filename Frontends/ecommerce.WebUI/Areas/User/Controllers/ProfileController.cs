using Microsoft.AspNetCore.Mvc;

namespace ecommerce.WebUI.Areas.User.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
