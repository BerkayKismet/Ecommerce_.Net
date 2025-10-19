using Microsoft.AspNetCore.Mvc;

namespace ecommerce.WebUI.ViewComponents.DefaultViewComponents
{
    public class _CarouseDefaultComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
