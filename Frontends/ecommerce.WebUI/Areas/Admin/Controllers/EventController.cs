using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ecommerce.DtoLayer.CatalogDtos.EventDtos;
using ecommerce.WebUI.Services.CatalogServices.EventServices;
using Newtonsoft.Json;
using System.Text;

namespace ecommerce.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/Event")]
    public class EventController : Controller
    {
        private readonly IEventService _eventService;

        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }

        void EventViewBagList()
        {
            ViewBag.v1 = "Ana Sayfa";
            ViewBag.v2 = "Etkinlikler";
            ViewBag.v3 = "Etkinlik Listesi";
            ViewBag.v0 = "Etkinlik İşlemleri";
        }

        [Route("Index")]
        public async Task<IActionResult> Index()
        {

            EventViewBagList();

            var values = await _eventService.GetAllEventAsync();
            return View(values);

        }

        [HttpGet]
        [Route("CreateEvent")]
        public IActionResult CreateEvent()
        {
            EventViewBagList();

            return View();
        }

        [HttpPost]
        [Route("CreateEvent")]
        public async Task<IActionResult> CreateEvent(CreateEventDto createEventDto)
        {
            await _eventService.CreateEventAsync(createEventDto);
            return RedirectToAction("Index", "Event", new { area = "Admin" });

        }
        [Route("DeleteEvent/{id}")]
        public async Task<IActionResult> DeleteEvent(string id)
        {
            await _eventService.DeleteEventAsync(id);
            return RedirectToAction("Index", "Event", new { area = "Admin" });
        }

        [Route("UpdateEvent/{id}")]
        [HttpGet]
        public async Task<IActionResult> UpdateEvent(string id)
        {

            EventViewBagList();
            var values = await _eventService.GetByIdEventAsync(id);
            return View(values);

        }

        [Route("UpdateEvent/{id}")]
        [HttpPost]
        public async Task<IActionResult> UpdateEvent(UpdateEventDto updateEventDto)
        {
            await _eventService.UpdateEventAsync(updateEventDto);
            return RedirectToAction("Index", "Event", new { area = "Admin" });
        }
    }
}
