using AutoMapper;
using OnionArcApp.Application.Features.Categories.Results;
using OnionArcApp.Domain.Entities;

namespace OnionArcApp.Application.Features.Categories.Mappings
{
    public class CategoryMappings : Profile
    {
        public CategoryMappings()
        {
            CreateMap<Category, GetAllCategoriesQueryResult>();
        }
    }
}
