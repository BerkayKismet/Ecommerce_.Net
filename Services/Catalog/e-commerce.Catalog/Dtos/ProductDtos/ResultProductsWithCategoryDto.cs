using ecommerce.Catalog.Dtos.CategoryDtos;
using ecommerce.Catalog.Entities;

namespace ecommerce.Catalog.Dtos.ProductDtos
{
    public class ResultProductWithCategoryDto
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; }
        public string ProductDescription { get; set; }
        public string CategoryId { get; set; }     
        public ResultCategoryDto Category { get; set; }     
    }
}
