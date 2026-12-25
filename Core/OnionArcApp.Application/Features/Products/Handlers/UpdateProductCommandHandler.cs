using AutoMapper;
using FluentValidation;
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
    public class UpdateProductCommandHandler(IRepository<Product> _repository, IMapper _mapper,
                                               IUnitOfWork _unitOfWork, IValidator<Product> _validator) : IRequestHandler<UpdateProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);

            if (product is null)
            {
                return BaseResult<object>.Fail("Ürün bulunamadı");
            }

            _mapper.Map(request, product);

            var validationResult = await _validator.ValidateAsync(product);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            _repository.Update(product);

            var result = await _unitOfWork.SaveChangesAsync();

            if (!result)
            {
                return BaseResult<object>.Fail("Güncelleme başarısız.");
            }

            return BaseResult<object>.Success();
        }
    }
}
