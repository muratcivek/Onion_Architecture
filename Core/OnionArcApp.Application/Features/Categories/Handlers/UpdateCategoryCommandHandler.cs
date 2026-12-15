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
    public class UpdateCategoryCommandHandler(IRepository<Category> _repository, IUnitOfWork _unitOfWork, IMapper _mapper, IValidator<Category> _validator)
    {
        public async Task<BaseResult<object>> Handle(UpdateCategoryCommand request)
        {
            var category = await _repository.GetByIdAsync(request.Id);
            if (category is null)
            {
                return BaseResult<object>.Fail("Kategori bulunamadı.");
            }
            
            category = _mapper.Map(request, category);

            var validationResult = await _validator.ValidateAsync(category);
            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            _repository.Update(category);
            var result = await _unitOfWork.SaveChangesAsync();
            if (!result)
            {
                return BaseResult<object>.Fail("Kategori güncellenirken bir hata oluştu.");
            }

            return BaseResult<object>.Success();
        }
    }
}
