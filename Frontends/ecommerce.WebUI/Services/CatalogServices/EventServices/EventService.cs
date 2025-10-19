using ecommerce.DtoLayer.CatalogDtos.EventDtos;
using Newtonsoft.Json;

namespace ecommerce.WebUI.Services.CatalogServices.EventServices
{
    public class EventService : IEventService
    {
        private readonly HttpClient _httpClient;

        public EventService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CreateEventAsync(CreateEventDto createEventDto)
        {
            await _httpClient.PostAsJsonAsync<CreateEventDto>("events", createEventDto);

        }

        public async Task DeleteEventAsync(string id)
        {
            await _httpClient.DeleteAsync("events/" + id);
        }

        public async Task<List<ResultEventDto>> GetAllEventAsync()
        {
            var responseMessage = await _httpClient.GetAsync("events");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultEventDto>>(jsonData);
            return values;
        }

        public async Task<UpdateEventDto> GetByIdEventAsync(string id)
        {
            var responseMessage = await _httpClient.GetAsync("events/" + id);
            var values = await responseMessage.Content.ReadFromJsonAsync<UpdateEventDto>();
            return values;
        }

        public async Task UpdateEventAsync(UpdateEventDto updateEventDto)
        {
            await _httpClient.PutAsJsonAsync<UpdateEventDto>("events", updateEventDto);
        }
    }
}
