using MediatR;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Products.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Queries
{
    public record GetProductByIdQuery(int id ) : IRequest<BaseResult<GetProductByIdQueryResult>>
    {
       
    }
}
