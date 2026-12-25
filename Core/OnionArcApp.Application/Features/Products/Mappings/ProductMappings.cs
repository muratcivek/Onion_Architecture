using AutoMapper;
using OnionArcApp.Application.Features.Products.Commands;
using OnionArcApp.Application.Features.Products.Results;
using OnionArcApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Mappings
{
    public class ProductMappings : Profile
    {
        public ProductMappings()
        {
            CreateMap<Product, GetAllProductsQueryResult>();
            CreateMap<CreateProductCommand, Product>();
            CreateMap<Product, GetProductByIdQueryResult>();
            CreateMap<UpdateProductCommand, Product>();
        }
    }
}
