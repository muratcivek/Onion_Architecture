using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Products.Queries;
using OnionArcApp.Application.Features.Products.Results;
using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Handlers
{
    public class GetProductByIdQueryHandler(IRepository<Product> _repository, IMapper _mapper) :IRequestHandler<GetProductByIdQuery,BaseResult<GetProductByIdQueryResult>>
    {
        public async Task<BaseResult<GetProductByIdQueryResult>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetQueryable().Include(x => x.Category).AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.id);

            if (product == null)
            {
                return BaseResult<GetProductByIdQueryResult>.Fail("Ürün bulunamadı.");
            }

            var result = _mapper.Map<GetProductByIdQueryResult>(product);
            return BaseResult<GetProductByIdQueryResult>.Success(result);
        }
    }
}
