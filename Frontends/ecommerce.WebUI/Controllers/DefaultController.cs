using Microsoft.AspNetCore.Mvc;

namespace ecommerce.WebUI.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {       
            ViewBag.directory1 = "EKampus";   
            ViewBag.directory2 = "Ana Sayfa";   
            ViewBag.directory3 = "Ürünler";
            return View();
        }
    }
}
