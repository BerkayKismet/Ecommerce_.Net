using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ecommerce.DtoLayer.CatalogDtos.EventDtos;
using ecommerce.WebUI.Services.CatalogServices.EventServices;

namespace ecommerce.WebUI.ViewComponents.DefaultViewComponents
{
    public class _VendorDefaultComponentPartial : ViewComponent
    {
        private readonly IEventService _eventService;

        public _VendorDefaultComponentPartial(IEventService eventService)
        {
            _eventService = eventService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
           var values = await _eventService.GetAllEventAsync();
            return View(values);
        }
    }
}
