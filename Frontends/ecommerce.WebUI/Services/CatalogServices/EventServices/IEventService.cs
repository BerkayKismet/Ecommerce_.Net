using ecommerce.DtoLayer.CatalogDtos.EventDtos;

namespace ecommerce.WebUI.Services.CatalogServices.EventServices
{
    public interface IEventService
    {
        Task<List<ResultEventDto>> GetAllEventAsync();
        Task CreateEventAsync(CreateEventDto createEventDto);
        Task UpdateEventAsync(UpdateEventDto updateEventDto);
        Task DeleteEventAsync(string id);
        Task<UpdateEventDto> GetByIdEventAsync(string id);
    }
}
