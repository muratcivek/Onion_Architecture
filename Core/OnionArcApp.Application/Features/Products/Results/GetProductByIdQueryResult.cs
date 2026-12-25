using OnionArcApp.Application.Features.Categories.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Results
{
    public class GetProductByIdQueryResult
    {
        public int Id { get; set; }
        public string Name { get; init; }
        public string Description { get; init; }
        public int Stock { get; init; }
        public decimal Price { get; init; }
        public int CategoryId { get; init; }

        public GetAllCategoriesQueryResult Category { get; init; }
    }
}
