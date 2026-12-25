using MediatR;
using OnionArcApp.Application.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Commands
{
    public class UpdateProductCommand : IRequest<BaseResult<object>>
    {
        public int Id { get; set; }
        public string? Name { get; init; }
        public string? Description { get; init; }
        public int Stock { get; init; }
        public decimal Price { get; init; }
        public int CategoryId { get; init; }
    }
}
