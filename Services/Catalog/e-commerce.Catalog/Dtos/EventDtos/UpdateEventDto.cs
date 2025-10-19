using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace ecommerce.Catalog.Dtos.EventDtos
{
    public class UpdateEventDto
    {
        public string EventId { get; set; }
        public string EventName { get; set; }
        public string ImageUrl { get; set; }
    }
}
