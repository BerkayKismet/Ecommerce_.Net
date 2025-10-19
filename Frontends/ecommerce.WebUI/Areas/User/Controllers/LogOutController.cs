using Microsoft.AspNetCore.Mvc;

namespace ecommerce.WebUI.Areas.User.Controllers
{
    public class LogOutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
