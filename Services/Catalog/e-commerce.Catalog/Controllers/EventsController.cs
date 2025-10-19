using ecommerce.Catalog.Dtos.EventDtos;
using ecommerce.Catalog.Services.EventServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ecommerce.Catalog.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService EventService)
        {
            _eventService = EventService;
        }

        
        [HttpGet]
        public async Task<IActionResult> EventList()
        {
            var values = await _eventService.GetAllEventAsync();
            return Ok(values);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(string id)
        {
            var values = await _eventService.GetByIdEventAsync(id);
            return Ok(values);
        }
       
        [HttpPost]
        public async Task<IActionResult> CreateEvent(CreateEventDto createEventDto)
        {
            await _eventService.CreateEventAsync(createEventDto);
            return Ok("Etkinlik Başarıyla Eklendi.");
        }
       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(string id)
        {
            await _eventService.DeleteEventAsync(id);
            return Ok("Etkinlik Başarıyla Silindi.");
        }
       
        [HttpPut]
        public async Task<IActionResult> UpdateEvent(UpdateEventDto updateEventDto)
        {
            await _eventService.UpdateEventAsync(updateEventDto);
            return Ok("Etkinlik Başarıyla Güncellendi");
        }
    }
}
