using AutoMapper;
using ecommerce.Catalog.Dtos.AboutDtos;
using ecommerce.Catalog.Dtos.CategoryDtos;
using ecommerce.Catalog.Dtos.EventDtos;
using ecommerce.Catalog.Dtos.ProductDetailDtos;
using ecommerce.Catalog.Dtos.ProductDtos;
using ecommerce.Catalog.Dtos.ProductImageDtos;
using ecommerce.Catalog.Entities;
using Microsoft.Extensions.Logging;

namespace ecommerce.Catalog.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<Product, ResultProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();
            CreateMap<Product, GetByIdProductDto>().ReverseMap();
            CreateMap<Product, CreateProductDto>().ReverseMap();

            CreateMap<ProductDetail, ResultProductDetailDto>().ReverseMap();
            CreateMap<ProductDetail, UpdateProductDetailDto>().ReverseMap();
            CreateMap<ProductDetail, GetByIdProductDetailDto>().ReverseMap();
            CreateMap<ProductDetail, CreateProductDetailDto>().ReverseMap();

            CreateMap<ProductImage, ResultProductImageDto>().ReverseMap();
            CreateMap<ProductImage, UpdateProductImageDto>().ReverseMap();
            CreateMap<ProductImage, GetByIdProductImageDto>().ReverseMap();
            CreateMap<ProductImage, CreateProductImageDto>().ReverseMap();

            CreateMap<Events, ResultEventDto>().ReverseMap();
            CreateMap<Events, UpdateEventDto>().ReverseMap();
            CreateMap<Events, GetByIdEventDto>().ReverseMap();
            CreateMap<Events, CreateEventDto>().ReverseMap();

            CreateMap<About, ResultAboutDto>().ReverseMap();
            CreateMap<About, UpdateAboutDto>().ReverseMap();
            CreateMap<About, GetByIdAboutDto>().ReverseMap();
            CreateMap<About, CreateAboutDto>().ReverseMap();

            CreateMap<Product,ResultProductWithCategoryDto>().ReverseMap();
        }
    }
}
