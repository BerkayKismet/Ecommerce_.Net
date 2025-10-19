using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecommerce.DtoLayer.CatalogDtos.EventDtos
{
    public class CreateEventDto
    {
        public string EventName { get; set; }
        public string ImageUrl { get; set; }
    }
}
