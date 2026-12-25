using MediatR;
using OnionArcApp.Application.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Commands
{
    public record RemoveProductCommand(int Id) : IRequest<BaseResult<object>>
    {
    }
}
