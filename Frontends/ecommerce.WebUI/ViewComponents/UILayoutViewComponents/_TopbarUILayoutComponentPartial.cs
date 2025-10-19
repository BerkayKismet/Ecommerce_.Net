using Microsoft.AspNetCore.Mvc;

namespace ecommerce.WebUI.ViewComponents.UILayoutViewComponents
{
    public class _TopbarUILayoutComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }        
    }
}
