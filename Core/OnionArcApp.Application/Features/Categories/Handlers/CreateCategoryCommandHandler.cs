using AutoMapper;
using FluentValidation;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Categories.Commands;
using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Categories.Handlers
{
    public class CreateCategoryCommandHandler(IRepository<Category> _repository, IMapper _mapper, IValidator<Category> _validator, IUnitOfWork _unitOfWork)
    {
        public async Task<BaseResult<object>> Handle(CreateCategoryCommand request)
        {
            var category = _mapper.Map<Category>(request);
            var validationResult = await _validator.ValidateAsync(category);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await _repository.CreateAsync(category);
            var result = await _unitOfWork.SaveChangesAsync();

            if(!result)
            {
                return BaseResult<object>.Fail("Kategori oluşturulamadı.");
            }

            return BaseResult<object>.Success(result);
        }
    }
}
