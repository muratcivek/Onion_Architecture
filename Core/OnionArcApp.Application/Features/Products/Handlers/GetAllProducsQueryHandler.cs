using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Products.Queries;
using OnionArcApp.Application.Features.Products.Results;
using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Domain.Entities;

namespace OnionArcApp.Application.Features.Products.Handlers
{
    public class GetAllProducsQueryHandler(IRepository<Product> _repository, IMapper _mapper) : IRequestHandler<GetAllProductsQuery, BaseResult<IList<GetAllProductsQueryResult>>>
    {
        public async Task<BaseResult<IList<GetAllProductsQueryResult>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
           var products = await _repository.GetQueryable().Include(x=>x.Category).AsNoTracking().ToListAsync();
           var result = _mapper.Map<IList<GetAllProductsQueryResult>>(products);

           return BaseResult<IList<GetAllProductsQueryResult>>.Success(result);
        }
    }
}
