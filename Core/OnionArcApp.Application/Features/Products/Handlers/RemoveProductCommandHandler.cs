using MediatR;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Products.Commands;
using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Handlers
{
    public class RemoveProductCommandHandler(
     IRepository<Product> _repository,
     IUnitOfWork _unitOfWork)
     : IRequestHandler<RemoveProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);

            if (product is null)
            {
                return BaseResult<object>.Fail("Ürün bulunamadı");
            }

            _repository.Delete(product);

            var result = await _unitOfWork.SaveChangesAsync();

            if (!result)
            {
                return BaseResult<object>.Fail("Silme işlemi başarısız.");
            }

            return BaseResult<object>.Success();
        }
    }
}
