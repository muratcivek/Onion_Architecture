using AutoMapper;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Categories.Results;
using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Categories.Handlers
{
    public class GetAllCategoriesQueryHandler(IRepository<Category> _repository, IMapper _mapper)
    {
        public async Task<BaseResult<List<GetAllCategoriesQueryResult>>> Handle()
        {
            var categories = await _repository.GetAllAsync();

            var mappedCategories = _mapper.Map<List<GetAllCategoriesQueryResult>>(categories);

            return BaseResult<List<GetAllCategoriesQueryResult>>.Success(mappedCategories);
        }
    }
}
