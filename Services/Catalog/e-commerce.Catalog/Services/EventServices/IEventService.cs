using ecommerce.Catalog.Dtos.CategoryDtos;
using ecommerce.Catalog.Dtos.EventDtos;

namespace ecommerce.Catalog.Services.EventServices
{
    public interface IEventService
    {
        Task<List<ResultEventDto>> GetAllEventAsync();
        Task CreateEventAsync(CreateEventDto createEventDto);
        Task UpdateEventAsync(UpdateEventDto updateEventDto);
        Task DeleteEventAsync(string id);
        Task<GetByIdEventDto> GetByIdEventAsync(string id);
        
    }
}
