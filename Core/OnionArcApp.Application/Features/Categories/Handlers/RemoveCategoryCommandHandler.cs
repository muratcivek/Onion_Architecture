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
    public class RemoveCategoryCommandHandler(IRepository<Category> _repository, IUnitOfWork _unitOfWork)
    {
        public async Task<BaseResult<object>> Handle(RemoveCategoryCommand request)
        {
            var category = await _repository.GetByIdAsync(request.Id);
            if (category is null)
            {
                return BaseResult<object>.Fail("Kategori bulunamadı");
            }

            _repository.Delete(category);
            await _unitOfWork.SaveChangesAsync();

            return BaseResult<object>.Success();
        }
    }
}
