using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommerce.DtoLayer.CatalogDtos.EventDtos
{
    public class UpdateEventDto
    {
        public string EventId { get; set; }
        public string EventName { get; set; }
        public string ImageUrl { get; set; }
    }
}
