using AutoMapper;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Categories.Queries;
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
    public class GetCategoryByIdQueryHandler(
    IRepository<Category> _repository,
    IMapper _mapper)
    {
        public async Task<BaseResult<GetCategoryByIdQueryResult>> Handle(GetCategoryByIdQuery request)
        {
            var category = await _repository.GetByIdAsync(request.Id);

            if (category is null)
            {
                return BaseResult<GetCategoryByIdQueryResult>.Fail("Kategori Bulunamadı");
            }

            var mappedCategory = _mapper.Map<GetCategoryByIdQueryResult>(category);

            return BaseResult<GetCategoryByIdQueryResult>.Success(mappedCategory);
        }
    }
}
