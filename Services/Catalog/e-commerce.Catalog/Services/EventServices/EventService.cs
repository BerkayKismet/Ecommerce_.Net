using AutoMapper;
using ecommerce.Catalog.Dtos.CategoryDtos;
using ecommerce.Catalog.Dtos.EventDtos;
using ecommerce.Catalog.Entities;
using ecommerce.Catalog.Settings;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace ecommerce.Catalog.Services.EventServices
{
    public class EventService : IEventService
    {
        private readonly IMongoCollection<Events> _eventCollection;
        private readonly IMapper _mapper;

        public EventService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _eventCollection = database.GetCollection<Events>(databaseSettings.EventsCollectionName);
            _mapper = mapper;
        }

        public async Task CreateEventAsync(CreateEventDto createEventDto)
        {
            var eventEntity = _mapper.Map<Events>(createEventDto);
            await _eventCollection.InsertOneAsync(eventEntity);
        }

        public async Task DeleteEventAsync(string id)
        {
            await _eventCollection.DeleteOneAsync(x => x.EventId == id); 
        }

        public Task<string?> GetAllBrandAsync()
        {
            throw new NotImplementedException();
        }
        public async Task<List<ResultEventDto>> GetAllEventAsync()
        {
            var events = await _eventCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultEventDto>>(events);
        }
       
        public async Task<GetByIdEventDto> GetByIdEventAsync(string id)
        {
            var eventEntity = await _eventCollection.Find(x => x.EventId == id).FirstOrDefaultAsync(); 
            return _mapper.Map<GetByIdEventDto>(eventEntity);
        }
        public async Task UpdateEventAsync(UpdateEventDto updateEventDto)
        {
            var eventEntity = _mapper.Map<Events>(updateEventDto);
            await _eventCollection.FindOneAndReplaceAsync(x => x.EventId == updateEventDto.EventId, eventEntity);
        }
    }
}
